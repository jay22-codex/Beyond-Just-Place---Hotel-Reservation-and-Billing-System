using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Model;

namespace BusinessLogic.Repository
{
    public class ReservationRepository
    {
        private readonly string connectionString = DatabaseConfig.ConnectionString;

        public List<Guest> SearchGuest(string keyword)
        {
            List<Guest> guests = new List<Guest>();

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"SELECT GuestId, GuestName, ContactNumber
                      FROM dbo.Guests
                      WHERE IsActive=1
                        AND (GuestName LIKE @keyword OR ContactNumber LIKE @keyword)
                      ORDER BY GuestName";

                SqlCommand command =
                    new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@keyword",
                    "%" + keyword + "%");

                SqlDataReader reader =
                    command.ExecuteReader();

                while (reader.Read())
                {
                    Guest guest = new Guest();

                    guest.GuestId =
                        Convert.ToInt32(reader["GuestId"]);

                    guest.GuestName =
                        reader["GuestName"].ToString();

                    guest.ContactNumber =
                        reader["ContactNumber"].ToString();

                    guests.Add(guest);
                }
            }

            return guests;
        }

        public int CreateGuest(
            string guestName,
            string contactNumber)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"INSERT INTO dbo.Guests
                      (GuestName, ContactNumber)
                      OUTPUT INSERTED.GuestId
                      VALUES
                      (@guestName, @contactNumber)";

                SqlCommand command =
                    new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@guestName",
                    guestName);

                command.Parameters.AddWithValue(
                    "@contactNumber",
                    contactNumber);

                return Convert.ToInt32(
                    command.ExecuteScalar());
            }
        }

        public List<string> GetRoomTypes()
        {
            List<string> types =
                new List<string>();

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"SELECT TypeName AS RoomType FROM dbo.RoomTypes
                      WHERE IsActive=1 ORDER BY TypeName";

                SqlCommand command =
                    new SqlCommand(query, connection);

                SqlDataReader reader =
                    command.ExecuteReader();

                while (reader.Read())
                {
                    types.Add(
                        reader["RoomType"].ToString());
                }
            }

            return types;
        }

        public List<Room> GetAvailableRooms(
            DateTime checkIn,
            DateTime checkOut,
            string roomType)
        {
            List<Room> rooms =
                new List<Room>();

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"SELECT
                        r.RoomId,
                        r.RoomNumber,
                        r.RoomType,
                        r.RoomRate,
                        r.RoomStatus
                      FROM dbo.Rooms r
                      WHERE r.RoomType = @roomType
                      AND ISNULL(r.RoomStatus, N'Available') = N'Available'
                      AND NOT EXISTS
                      (
                          SELECT 1
                          FROM dbo.Reservations res
                          WHERE res.ReservationStatus IN
                          ('Pending', 'Confirmed', 'Checked In')
                          AND (res.CheckInDate < CONVERT(date,@checkOut) OR
                               (res.CheckInDate=CONVERT(date,@checkOut) AND res.CheckInTime<CONVERT(time,@checkOut)))
                          AND (res.CheckOutDate > CONVERT(date,@checkIn) OR
                               (res.CheckOutDate=CONVERT(date,@checkIn) AND res.CheckOutTime>CONVERT(time,@checkIn)))
                          AND
                          (
                              EXISTS
                              (
                                  SELECT 1
                                  FROM dbo.ReservationRooms rr
                                  WHERE rr.ReservationId = res.ReservationId
                                    AND rr.RoomId = r.RoomId
                              )
                              OR
                              (
                                  NOT EXISTS
                                  (
                                      SELECT 1
                                      FROM dbo.ReservationRooms rr2
                                      WHERE rr2.ReservationId = res.ReservationId
                                  )
                                  AND res.RoomId = r.RoomId
                              )
                          )
                      )
                      ORDER BY r.RoomNumber";

                SqlCommand command =
                    new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@roomType",
                    roomType);

                command.Parameters.AddWithValue(
                    "@checkIn",
                    checkIn.TimeOfDay == TimeSpan.Zero ? checkIn.Date.AddHours(14) : checkIn);

                command.Parameters.AddWithValue(
                    "@checkOut",
                    checkOut.TimeOfDay == TimeSpan.Zero ? checkOut.Date.AddHours(12) : checkOut);

                SqlDataReader reader =
                    command.ExecuteReader();

                while (reader.Read())
                {
                    Room room = new Room();

                    room.RoomId =
                        Convert.ToInt32(
                            reader["RoomId"]);

                    room.RoomNumber =
                        reader["RoomNumber"].ToString();

                    room.RoomType =
                        reader["RoomType"].ToString();

                    room.RoomRate =
                        Convert.ToDecimal(
                            reader["RoomRate"]);

                    room.RoomStatus =
                        reader["RoomStatus"].ToString();

                    rooms.Add(room);
                }
            }

            return rooms;
        }

        public int CreateReservation(
            int guestId,
            int roomId,
            DateTime checkIn,
            DateTime checkOut,
            string status)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int reservationId;
                        decimal rate;
                        decimal? fee;

                        using (SqlCommand room = new SqlCommand(
                            @"SELECT RoomRate, ReservationFee
                              FROM dbo.Rooms
                              WHERE RoomId=@roomId", connection, transaction))
                        {
                            room.Parameters.Add("@roomId", SqlDbType.Int).Value = roomId;
                            using (SqlDataReader reader = room.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new InvalidOperationException("Room was not found.");
                                rate = Convert.ToDecimal(reader["RoomRate"]);
                                fee = ReservationDetailsService.FixedReservationFee;
                            }
                        }

                        using (SqlCommand command = new SqlCommand(
                            @"INSERT INTO dbo.Reservations
                              (GuestId, RoomId, CheckInDate, CheckOutDate, CheckInTime, CheckOutTime,
                               ReservationStatus, RoomCount, ReservationFeeAmount)
                              OUTPUT INSERTED.ReservationId
                              VALUES
                              (@guestId, @roomId, @checkIn, @checkOut, @inTime, @outTime, @status, 1, @bookingFee)",
                            connection, transaction))
                        {
                            command.Parameters.Add("@guestId", SqlDbType.Int).Value = guestId;
                            command.Parameters.Add("@roomId", SqlDbType.Int).Value = roomId;
                            command.Parameters.Add("@checkIn", SqlDbType.Date).Value = checkIn.Date;
                            command.Parameters.Add("@checkOut", SqlDbType.Date).Value = checkOut.Date;
                            command.Parameters.Add("@inTime", SqlDbType.Time).Value =
                                checkIn.TimeOfDay == TimeSpan.Zero ? TimeSpan.FromHours(14) : checkIn.TimeOfDay;
                            command.Parameters.Add("@outTime", SqlDbType.Time).Value =
                                checkOut.TimeOfDay == TimeSpan.Zero ? TimeSpan.FromHours(12) : checkOut.TimeOfDay;
                            command.Parameters.Add("@status", SqlDbType.NVarChar, 30).Value = status;
                            SqlParameter bookingFee = command.Parameters.Add("@bookingFee", SqlDbType.Decimal);
                            bookingFee.Precision = 18; bookingFee.Scale = 2; bookingFee.Value = ReservationDetailsService.FixedReservationFee;
                            reservationId = Convert.ToInt32(command.ExecuteScalar());
                        }

                        using (SqlCommand child = new SqlCommand(
                            @"INSERT INTO dbo.ReservationRooms
                              (ReservationId, RoomId, RoomRateSnapshot, ReservationFeeSnapshot)
                              VALUES (@reservationId, @roomId, @rate, @fee)",
                            connection, transaction))
                        {
                            child.Parameters.Add("@reservationId", SqlDbType.Int).Value = reservationId;
                            child.Parameters.Add("@roomId", SqlDbType.Int).Value = roomId;
                            SqlParameter rp = child.Parameters.Add("@rate", SqlDbType.Decimal);
                            rp.Precision = 18; rp.Scale = 2; rp.Value = rate;
                            SqlParameter fp = child.Parameters.Add("@fee", SqlDbType.Decimal);
                            fp.Precision = 18; fp.Scale = 2;
                            fp.Value = fee.HasValue ? (object)fee.Value : DBNull.Value;
                            child.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return reservationId;
                    }
                    catch
                    {
                        try { transaction.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        public int CancelReservation(int guestId)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"UPDATE dbo.Reservations
                      SET ReservationStatus = 'Cancelled'
                      WHERE ReservationId =
                      (
                          SELECT TOP 1 ReservationId
                          FROM dbo.Reservations
                          WHERE GuestId = @guestId
                          AND ReservationStatus IN
                          ('Pending', 'Confirmed')
                          ORDER BY ReservationId DESC
                      )";

                SqlCommand command =
                    new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@guestId",
                    guestId);

                return command.ExecuteNonQuery();
            }
        }

        public DataTable SearchCheckInReservations(
            string guestName)
        {
            DataTable table =
                new DataTable();

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"SELECT
                        r.ReservationId,
                        g.GuestName,
                        COALESCE(NULLIF(
                            STUFF((
                                SELECT N', ' + rm2.RoomNumber
                                FROM dbo.ReservationRooms rr2
                                INNER JOIN dbo.Rooms rm2 ON rm2.RoomId = rr2.RoomId
                                WHERE rr2.ReservationId = r.ReservationId
                                ORDER BY rm2.RoomNumber
                                FOR XML PATH(''), TYPE
                            ).value('.', 'nvarchar(max)'), 1, 2, N''), N''), rm.RoomNumber) AS RoomNumber,
                        r.CheckInDate,
                        r.ReservationStatus
                      FROM dbo.Reservations r
                      INNER JOIN dbo.Guests g
                      ON r.GuestId = g.GuestId
                      INNER JOIN dbo.Rooms rm
                      ON r.RoomId = rm.RoomId
                      WHERE g.GuestName LIKE @guestName
                      AND r.ReservationStatus IN
                      ('Pending', 'Confirmed')
                      ORDER BY r.ReservationId DESC";

                SqlCommand command =
                    new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@guestName",
                    "%" + guestName + "%");

                SqlDataAdapter adapter =
                    new SqlDataAdapter(command);

                adapter.Fill(table);
            }

            return table;
        }

        public void CheckInGuest(int reservationId)
        {
            // Keep legacy callers on the same ID, confirmation and date/time rules
            // used by the active Front Desk check-in screen.
            if (!new FrontDeskOperationsService().CheckIn(reservationId))
                throw new InvalidOperationException(
                    "Check-in was blocked. Confirm the reservation, verify the guest ID, " +
                    "and check that the scheduled arrival time has been reached.");
        }

        public int GetTodayReservationCount()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"SELECT COUNT(*)
                      FROM dbo.Reservations
                      WHERE CAST(CheckInDate AS DATE) =
                            CAST(GETDATE() AS DATE)
                      AND EXISTS(SELECT 1 FROM dbo.Guests g WHERE g.GuestId=dbo.Reservations.GuestId AND g.IsActive=1)
                      AND ReservationStatus <> 'Cancelled'";

                SqlCommand command =
                    new SqlCommand(query, connection);

                return Convert.ToInt32(
                    command.ExecuteScalar());
            }
        }

        public int GetCurrentCheckedInCount()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"SELECT COUNT(*)
                      FROM dbo.Reservations
                      WHERE ReservationStatus = 'Checked In'
                      AND EXISTS(SELECT 1 FROM dbo.Guests g WHERE g.GuestId=dbo.Reservations.GuestId AND g.IsActive=1)";

                SqlCommand command =
                    new SqlCommand(query, connection);

                return Convert.ToInt32(
                    command.ExecuteScalar());
            }
        }

        public int GetExpectedCheckInsTodayCount()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"SELECT COUNT(*)
                      FROM dbo.Reservations
                      WHERE CAST(CheckInDate AS DATE) =
                            CAST(GETDATE() AS DATE)
                      AND EXISTS(SELECT 1 FROM dbo.Guests g WHERE g.GuestId=dbo.Reservations.GuestId AND g.IsActive=1)
                      AND ReservationStatus IN
                      ('Pending', 'Confirmed')";

                SqlCommand command =
                    new SqlCommand(query, connection);

                return Convert.ToInt32(
                    command.ExecuteScalar());
            }
        }

        public int GetPendingReservationCount()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"SELECT COUNT(*)
                      FROM dbo.Reservations
                      WHERE ReservationStatus = 'Pending'
                      AND EXISTS(SELECT 1 FROM dbo.Guests g WHERE g.GuestId=dbo.Reservations.GuestId AND g.IsActive=1)";

                SqlCommand command =
                    new SqlCommand(query, connection);

                return Convert.ToInt32(
                    command.ExecuteScalar());
            }
        }

        public List<string> GetLatestActivity()
        {
            List<string> activities =
                new List<string>();

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"SELECT TOP 10
                        r.ReservationId,
                        g.GuestName,
                        COALESCE(NULLIF(
                            STUFF((
                                SELECT N', ' + rm2.RoomNumber
                                FROM dbo.ReservationRooms rr2
                                INNER JOIN dbo.Rooms rm2 ON rm2.RoomId = rr2.RoomId
                                WHERE rr2.ReservationId = r.ReservationId
                                ORDER BY rm2.RoomNumber
                                FOR XML PATH(''), TYPE
                            ).value('.', 'nvarchar(max)'), 1, 2, N''), N''), rm.RoomNumber) AS RoomNumber,
                        r.ReservationStatus
                      FROM dbo.Reservations r
                      INNER JOIN dbo.Guests g
                      ON r.GuestId = g.GuestId
                      INNER JOIN dbo.Rooms rm
                      ON r.RoomId = rm.RoomId
                      ORDER BY r.ReservationId DESC";

                SqlCommand command =
                    new SqlCommand(query, connection);

                SqlDataReader reader =
                    command.ExecuteReader();

                while (reader.Read())
                {
                    string activity =
                        "Reservation #" +
                        reader["ReservationId"] +
                        " - " +
                        reader["GuestName"] +
                        " - Room " +
                        reader["RoomNumber"] +
                        " - " +
                        reader["ReservationStatus"];

                    activities.Add(activity);
                }
            }

            return activities;
        }
    }
}