using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Model;

namespace BusinessLogic
{
    public class AvailableRoomInfo
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; }
        public string RoomType { get; set; }
        public decimal RoomRate { get; set; }
        public int? RoomCapacity { get; set; }
        public int BedCount { get; set; }
        public int SizeSqm { get; set; }
        public string Description { get; set; }
        public decimal? ReservationFee { get; set; }
    }

    public class ReservationDetailsService
    {
        public const decimal FixedReservationFee = 1000m;
        private readonly string connectionString = DatabaseConfig.ConnectionString;

        public Guest GetGuest(int guestId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT GuestId, GuestName, ContactNumber,
                         Email, HomeAddress, IdType,IdNumber,IdVerified,IsActive
                  FROM dbo.Guests
                  WHERE GuestId = @id", connection))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = guestId;
                connection.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;

                    return new Guest
                    {
                        GuestId = Convert.ToInt32(reader["GuestId"]),
                        GuestName = Convert.ToString(reader["GuestName"]),
                        ContactNumber = Convert.ToString(reader["ContactNumber"]),
                        Email = Convert.ToString(reader["Email"]),
                        HomeAddress = Convert.ToString(reader["HomeAddress"]),
                        IdType = Convert.ToString(reader["IdType"]),
                        IdNumber = Convert.ToString(reader["IdNumber"]),
                        IdVerified = Convert.ToBoolean(reader["IdVerified"]),
                        IsActive = Convert.ToBoolean(reader["IsActive"])
                    };
                }
            }
        }

        public Guest SaveGuest(Guest guest)
        {
            if (guest == null ||
                string.IsNullOrWhiteSpace(guest.GuestName) ||
                string.IsNullOrWhiteSpace(guest.ContactNumber))
                throw new InvalidOperationException(
                    "Guest name and contact number are required.");

            if (guest.GuestName.Trim().Length > 255 ||
                guest.ContactNumber.Trim().Length > 50 ||
                (guest.Email ?? "").Length > 254 ||
                (guest.HomeAddress ?? "").Length > 500 ||
                (guest.IdType ?? "").Length > 50 || (guest.IdNumber ?? "").Length > 100)
                throw new InvalidOperationException(
                    "One of the guest fields is too long.");

            string sql = guest.GuestId == 0
                ? @"INSERT INTO dbo.Guests
                    (GuestName, ContactNumber, Email, HomeAddress, IdType,IdNumber)
                    OUTPUT INSERTED.GuestId
                    VALUES (@name, @contact, @email, @address, @idType,@idNumber)"
                : @"UPDATE dbo.Guests
                    SET GuestName = @name,
                        ContactNumber = @contact,
                        Email = @email,
                        HomeAddress = @address,
                        IdType = @idType,
                        IdNumber = @idNumber,
                        IdVerified = CASE WHEN ISNULL(IdNumber,N'')=ISNULL(@idNumber,N'') THEN IdVerified ELSE 0 END
                    WHERE GuestId = @id AND IsActive=1";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 255).Value = guest.GuestName.Trim();
                cmd.Parameters.Add("@contact", SqlDbType.NVarChar, 50).Value = guest.ContactNumber.Trim();
                cmd.Parameters.Add("@email", SqlDbType.NVarChar, 254).Value = NullIfEmpty(guest.Email);
                cmd.Parameters.Add("@address", SqlDbType.NVarChar, 500).Value = NullIfEmpty(guest.HomeAddress);
                cmd.Parameters.Add("@idType", SqlDbType.NVarChar, 50).Value = NullIfEmpty(guest.IdType);
                cmd.Parameters.Add("@idNumber",SqlDbType.NVarChar,100).Value=NullIfEmpty(guest.IdNumber);

                connection.Open();

                if (guest.GuestId == 0)
                {
                    guest.GuestId = Convert.ToInt32(cmd.ExecuteScalar());
                }
                else
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = guest.GuestId;
                    if (cmd.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException(
                            "Guest record not found. Search again.");
                }
            }

            return guest;
        }

        public List<AvailableRoomInfo> GetAvailableRooms(
            DateTime checkIn,
            DateTime checkOut,
            string roomType)
        {
            if (checkOut <= checkIn)
                throw new InvalidOperationException(
                    "Check-out date must be after check-in date.");

            if (string.IsNullOrWhiteSpace(roomType))
                throw new InvalidOperationException("Select a room type.");

            List<AvailableRoomInfo> rooms = new List<AvailableRoomInfo>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT rm.RoomId, rm.RoomNumber, rm.RoomType,
                         rm.RoomRate, rm.RoomCapacity, rm.ReservationFee,
                         rm.BedCount,rm.SizeSqm,rm.Description
                  FROM dbo.Rooms rm
                  WHERE rm.RoomType = @type
                    AND ISNULL(rm.RoomStatus, N'Available') = N'Available'
                    AND rm.IsActive=1
                    AND EXISTS(SELECT 1 FROM dbo.RoomTypes rt WHERE rt.TypeName=rm.RoomType AND rt.IsActive=1)
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM dbo.Reservations r
                        WHERE r.ReservationStatus IN ('Pending','Confirmed','Checked In')
                          AND (r.CheckInDate < CAST(@checkOut AS date) OR (r.CheckInDate = CAST(@checkOut AS date) AND r.CheckInTime < CAST(@checkOut AS time)))
                          AND (r.CheckOutDate > CAST(@checkIn AS date) OR (r.CheckOutDate = CAST(@checkIn AS date) AND r.CheckOutTime > CAST(@checkIn AS time)))
                          AND
                          (
                              EXISTS
                              (
                                  SELECT 1
                                  FROM dbo.ReservationRooms rr
                                  WHERE rr.ReservationId = r.ReservationId
                                    AND rr.RoomId = rm.RoomId
                              )
                              OR
                              (
                                  NOT EXISTS
                                  (
                                      SELECT 1
                                      FROM dbo.ReservationRooms rr2
                                      WHERE rr2.ReservationId = r.ReservationId
                                  )
                                  AND r.RoomId = rm.RoomId
                              )
                          )
                    )
                  ORDER BY rm.RoomNumber", connection))
            {
                cmd.Parameters.Add("@type", SqlDbType.NVarChar, 100).Value = roomType.Trim();
                cmd.Parameters.Add("@checkIn", SqlDbType.DateTime2).Value = checkIn;
                cmd.Parameters.Add("@checkOut", SqlDbType.DateTime2).Value = checkOut;

                connection.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rooms.Add(new AvailableRoomInfo
                        {
                            RoomId = Convert.ToInt32(reader["RoomId"]),
                            RoomNumber = Convert.ToString(reader["RoomNumber"]),
                            RoomType = Convert.ToString(reader["RoomType"]),
                            RoomRate = Convert.ToDecimal(reader["RoomRate"]),
                            RoomCapacity = reader["RoomCapacity"] == DBNull.Value
                                ? (int?)null : Convert.ToInt32(reader["RoomCapacity"]),
                            ReservationFee = reader["ReservationFee"] == DBNull.Value
                                ? (decimal?)null : Convert.ToDecimal(reader["ReservationFee"]),
                            BedCount=reader["BedCount"]==DBNull.Value?0:Convert.ToInt32(reader["BedCount"]),
                            SizeSqm=reader["SizeSqm"]==DBNull.Value?0:Convert.ToInt32(reader["SizeSqm"]),
                            Description=Convert.ToString(reader["Description"])
                        });
                    }
                }
            }

            return rooms;
        }

        // Compatibility overload for older code that still passes one room.
        public int CreateReservation(
            int guestId,
            AvailableRoomInfo room,
            DateTime checkIn,
            DateTime checkOut,
            int guests,
            int adults,
            int children,
            int roomCount,
            string request,
            string feePaymentMethod)
        {
            List<AvailableRoomInfo> rooms = new List<AvailableRoomInfo>();
            if (room != null) rooms.Add(room);

            return CreateReservation(
                guestId, rooms, checkIn, checkOut,
                guests, adults, children, roomCount,
                request, feePaymentMethod);
        }

        // Existing guest booking API remains supported.
        public int CreateReservation(int guestId, IList<AvailableRoomInfo> requestedRooms,
            DateTime checkIn, DateTime checkOut, int guests, int adults,
            int children, int roomCount, string request, string feePaymentMethod)
        {
            return CreateReservationInternal(guestId, null, requestedRooms,checkIn,checkOut,
                guests,adults,children,roomCount,request,feePaymentMethod);
        }

        // Customers may attach a GCash receipt to their OWN Pending reservation.
        // This never marks money Paid; only staff can verify the actual hotel account.
        public void SubmitGuestDepositReference(int accountId, int reservationId, string reference)
        {
            reference=(reference??"").Trim();
            if (accountId<=0 || reservationId<=0 || reference.Length<6 || reference.Length>100 ||
                !System.Text.RegularExpressions.Regex.IsMatch(reference,@"^[a-zA-Z0-9-]+$"))
                throw new InvalidOperationException("Enter a valid GCash reference number.");
            using (SqlConnection connection=new SqlConnection(connectionString))
            {
                connection.Open();
                using(SqlTransaction tx=connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        using(SqlCommand paymentCheck=new SqlCommand(
                            "SELECT COUNT(*) FROM dbo.Payments WHERE PaymentReference=@ref",connection,tx))
                        {
                            paymentCheck.Parameters.Add("@ref",SqlDbType.NVarChar,100).Value=reference;
                            if(Convert.ToInt32(paymentCheck.ExecuteScalar())>0)
                                throw new InvalidOperationException("This GCash reference is already used.");
                        }
                        using(SqlCommand save=new SqlCommand(@"
UPDATE dbo.Reservations SET ReservationFeeReference=@ref,
    ReservationFeePaymentMethod=N'GCash',ReservationFeeStatus=N'Awaiting Verification'
WHERE ReservationId=@reservation AND CustomerAccountId=@account
  AND ReservationStatus=N'Pending' AND ISNULL(ReservationFeeAmount,0)>0
  AND ISNULL(ReservationFeeStatus,N'Unpaid')=N'Unpaid'",connection,tx))
                        {
                            save.Parameters.Add("@ref",SqlDbType.NVarChar,100).Value=reference;
                            save.Parameters.Add("@reservation",SqlDbType.Int).Value=reservationId;
                            save.Parameters.Add("@account",SqlDbType.Int).Value=accountId;
                            try
                            {
                                if(save.ExecuteNonQuery()!=1)
                                    throw new InvalidOperationException("Booking is not eligible for GCash reference submission.");
                            }
                            catch(SqlException ex) when(ex.Number==2601 || ex.Number==2627)
                            {
                                throw new InvalidOperationException("This reference is already submitted on another reservation.",ex);
                            }
                        }
                        tx.Commit();
                    }
                    catch { try{if(tx.Connection!=null)tx.Rollback();}catch{}throw; }
                }
            }
        }

        // Saves a NEW guest and the complete reservation in a single SQL transaction.
        // If the room becomes unavailable, neither guest nor booking is committed.
        public int CreateReservationWithGuest(Guest guest, IList<AvailableRoomInfo> requestedRooms,
            DateTime checkIn, DateTime checkOut, int guests, int adults,
            int children, int roomCount, string request, string feePaymentMethod, int? customerAccountId = null, string paymentReference = null)
        {
            if (guest == null || string.IsNullOrWhiteSpace(guest.GuestName) ||
                string.IsNullOrWhiteSpace(guest.ContactNumber) ||
                guest.GuestName.Trim().Length > 255 || guest.ContactNumber.Trim().Length > 50 ||
                (guest.Email ?? "").Length > 254 || (guest.HomeAddress ?? "").Length > 500 ||
                (guest.IdType ?? "").Length > 50 || (guest.IdNumber ?? "").Length > 100)
                throw new InvalidOperationException("Enter valid guest details before making a reservation.");
            return CreateReservationInternal(0, guest, requestedRooms,checkIn,checkOut,
                guests,adults,children,roomCount,request,feePaymentMethod,customerAccountId,paymentReference);
        }

        private int CreateReservationInternal(int guestId, Guest newGuest,
            IList<AvailableRoomInfo> requestedRooms, DateTime checkIn,DateTime checkOut,
            int guests,int adults,int children,int roomCount,string request,string feePaymentMethod,
            int? customerAccountId = null, string paymentReference = null)
        {
            if (guestId <= 0 && newGuest == null)
                throw new InvalidOperationException("Save/select a guest first.");

            if (requestedRooms == null || requestedRooms.Count == 0)
                throw new InvalidOperationException("Select at least one available room.");

            if (roomCount < 1 || requestedRooms.Count != roomCount)
                throw new InvalidOperationException(
                    "Select exactly " + roomCount + " room(s) for this reservation.");

            if (requestedRooms.Select(r => r.RoomId).Distinct().Count() != requestedRooms.Count)
                throw new InvalidOperationException("The same room cannot be selected twice.");

            if (checkOut <= checkIn)
                throw new InvalidOperationException("Check-out must be after check-in.");

            if (guests <= 0 || adults < 1 || children < 0 || adults + children != guests)
                throw new InvalidOperationException(
                    "Number of Guests must equal Adults + Children (at least one adult).");

            paymentReference = (paymentReference ?? "").Trim();
            if (customerAccountId.HasValue && customerAccountId.Value <= 0)
                throw new InvalidOperationException("You must sign in with a guest account.");
            if (customerAccountId.HasValue && feePaymentMethod != "GCash")
                throw new InvalidOperationException("Guest reservations require GCash payment and a transaction reference.");
            if (paymentReference.Length > 0 && (feePaymentMethod != "GCash" ||
                paymentReference.Length < 6 || paymentReference.Length > 100 ||
                !System.Text.RegularExpressions.Regex.IsMatch(paymentReference,@"^[a-zA-Z0-9-]+$")))
                throw new InvalidOperationException("Enter a valid GCash reference number.");
            if (feePaymentMethod == "GCash" && paymentReference.Length == 0)
                throw new InvalidOperationException("The GCash reference is required for this payment method.");
            if (!string.IsNullOrWhiteSpace(request) && request.Length > 1000)
                throw new InvalidOperationException(
                    "Special requests must be 1000 characters or fewer.");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        if (customerAccountId.HasValue)
                        {
                            using (SqlCommand accountCheck = new SqlCommand(
                                "SELECT COUNT(*) FROM dbo.CustomerAccounts WITH (UPDLOCK, HOLDLOCK) " +
                                "WHERE CustomerAccountId=@customer AND IsActive=1", connection, transaction))
                            {
                                accountCheck.Parameters.Add("@customer", SqlDbType.Int).Value = customerAccountId.Value;
                                if (Convert.ToInt32(accountCheck.ExecuteScalar()) != 1)
                                    throw new InvalidOperationException("Guest login expired or inactive. Please sign in again.");
                            }
                        }
                        if (newGuest != null)
                        {
                            using(SqlCommand insertGuest=new SqlCommand(@"
INSERT INTO dbo.Guests(GuestName,ContactNumber,Email,HomeAddress,IdType,IdNumber)
OUTPUT INSERTED.GuestId
VALUES(@name,@contact,@email,@address,@type,@number)", connection,transaction))
                            {
                                insertGuest.Parameters.Add("@name",SqlDbType.NVarChar,255).Value=newGuest.GuestName.Trim();
                                insertGuest.Parameters.Add("@contact",SqlDbType.NVarChar,50).Value=newGuest.ContactNumber.Trim();
                                insertGuest.Parameters.Add("@email",SqlDbType.NVarChar,254).Value=
                                    string.IsNullOrWhiteSpace(newGuest.Email)?(object)DBNull.Value:newGuest.Email.Trim();
                                insertGuest.Parameters.Add("@address",SqlDbType.NVarChar,500).Value=
                                    string.IsNullOrWhiteSpace(newGuest.HomeAddress)?(object)DBNull.Value:newGuest.HomeAddress.Trim();
                                insertGuest.Parameters.Add("@type",SqlDbType.NVarChar,50).Value=
                                    string.IsNullOrWhiteSpace(newGuest.IdType)?(object)DBNull.Value:newGuest.IdType.Trim();
                                insertGuest.Parameters.Add("@number",SqlDbType.NVarChar,100).Value=
                                    string.IsNullOrWhiteSpace(newGuest.IdNumber)?(object)DBNull.Value:newGuest.IdNumber.Trim();
                                guestId=Convert.ToInt32(insertGuest.ExecuteScalar());
                            }
                        }
                        using (SqlCommand checkGuest = new SqlCommand(
                            "SELECT COUNT(*) FROM dbo.Guests WHERE GuestId=@id AND IsActive=1",
                            connection, transaction))
                        {
                            checkGuest.Parameters.Add("@id", SqlDbType.Int).Value = guestId;
                            if (Convert.ToInt32(checkGuest.ExecuteScalar()) != 1)
                                throw new InvalidOperationException(
                                    "The selected guest is inactive or no longer exists. Select an active guest.");
                        }

                        List<AvailableRoomInfo> confirmedRooms =
                            new List<AvailableRoomInfo>();

                        foreach (AvailableRoomInfo requested in requestedRooms)
                        {
                            AvailableRoomInfo current = LoadAndLockRoom(
                                connection, transaction, requested.RoomId);

                            if (current == null)
                                throw new InvalidOperationException(
                                    "One of the selected rooms no longer exists.");

                            if (current.RoomRate != requested.RoomRate)
                                throw new InvalidOperationException(
                                    "The rate for Room " + current.RoomNumber +
                                    " changed. Check availability again.");

                            if (RoomHasConflict(connection, transaction,
                                current.RoomId, checkIn, checkOut))
                                throw new InvalidOperationException(
                                    "Room " + current.RoomNumber +
                                    " has just been reserved. Check availability again.");

                            confirmedRooms.Add(current);
                        }

                        bool allCapacitiesKnown =
                            confirmedRooms.All(r => r.RoomCapacity.HasValue && r.RoomCapacity.Value > 0);

                        if (!allCapacitiesKnown)
                            throw new InvalidOperationException("One or more selected rooms have no capacity set. Ask Admin to configure them.");

                        if (allCapacitiesKnown)
                        {
                            int totalCapacity = confirmedRooms.Sum(
                                r => r.RoomCapacity.GetValueOrDefault());

                            if (guests > totalCapacity)
                                throw new InvalidOperationException(
                                    "The selected rooms can hold only " + totalCapacity +
                                    " guest(s). Add more rooms or choose larger rooms.");
                        }

                        decimal totalReservationFee = FixedReservationFee;
                        if (customerAccountId.HasValue && feePaymentMethod == "GCash" && totalReservationFee <= 0m)
                            throw new InvalidOperationException("There is no reservation fee to pay for these rooms.");
                        if (!string.IsNullOrEmpty(paymentReference))
                        {
                            using (SqlCommand duplicatePayment = new SqlCommand(
                                "SELECT COUNT(*) FROM dbo.Payments WHERE PaymentReference=@ref",connection,transaction))
                            {
                                duplicatePayment.Parameters.Add("@ref",SqlDbType.NVarChar,100).Value=paymentReference;
                                if (Convert.ToInt32(duplicatePayment.ExecuteScalar())>0)
                                    throw new InvalidOperationException("This payment reference has already been used.");
                            }
                        }


                        int newId;
                        int primaryRoomId = confirmedRooms[0].RoomId;

                        using (SqlCommand insert = new SqlCommand(
                            @"INSERT INTO dbo.Reservations
                              (
                                  GuestId, RoomId, CustomerAccountId,
                                  CheckInDate, CheckOutDate, CheckInTime, CheckOutTime,
                                  ReservationStatus,
                                  NumberOfGuests, Adults, Children,
                                  RoomCount, SpecialRequest,
                                  ReservationFeeAmount,
                                  ReservationFeePaymentMethod,
                                  ReservationFeeReference,
                                  ReservationFeeStatus
                              )
                              OUTPUT INSERTED.ReservationId
                              VALUES
                              (
                                  @guestId, @roomId, @customerId,
                                  @checkIn, @checkOut, @checkInTime, @checkOutTime,
                                  N'Pending',
                                  @guests, @adults, @children,
                                  @roomCount, @request,
                                  @fee, @feeMethod, @feeReference,
                                  @feeStatus
                              )", connection, transaction))
                        {
                            insert.Parameters.Add("@guestId", SqlDbType.Int).Value = guestId;
                            insert.Parameters.Add("@roomId", SqlDbType.Int).Value = primaryRoomId;
                            insert.Parameters.Add("@customerId", SqlDbType.Int).Value =
                                customerAccountId.HasValue ? (object)customerAccountId.Value : DBNull.Value;
                            insert.Parameters.Add("@checkIn", SqlDbType.Date).Value = checkIn.Date;
                            insert.Parameters.Add("@checkOut", SqlDbType.Date).Value = checkOut.Date;
                            insert.Parameters.Add("@checkInTime", SqlDbType.Time).Value = checkIn.TimeOfDay;
                            insert.Parameters.Add("@checkOutTime", SqlDbType.Time).Value = checkOut.TimeOfDay;
                            insert.Parameters.Add("@guests", SqlDbType.Int).Value = guests;
                            insert.Parameters.Add("@adults", SqlDbType.Int).Value = adults;
                            insert.Parameters.Add("@children", SqlDbType.Int).Value = children;
                            insert.Parameters.Add("@roomCount", SqlDbType.Int).Value = roomCount;
                            insert.Parameters.Add("@request", SqlDbType.NVarChar, 1000).Value = NullIfEmpty(request);

                            SqlParameter fee = insert.Parameters.Add("@fee", SqlDbType.Decimal);
                            fee.Precision = 18;
                            fee.Scale = 2;
                            fee.Value = totalReservationFee;

                            insert.Parameters.Add("@feeMethod", SqlDbType.NVarChar, 30).Value =
                                NullIfEmpty(feePaymentMethod);
                            insert.Parameters.Add("@feeReference",SqlDbType.NVarChar,100).Value = NullIfEmpty(paymentReference);
                            insert.Parameters.Add("@feeStatus",SqlDbType.NVarChar,30).Value =
                                !string.IsNullOrEmpty(paymentReference) ? "Awaiting Verification" : "Unpaid";

                            newId = Convert.ToInt32(insert.ExecuteScalar());
                        }

                        foreach (AvailableRoomInfo room in confirmedRooms)
                        {
                            using (SqlCommand roomInsert = new SqlCommand(
                                @"INSERT INTO dbo.ReservationRooms
                                  (ReservationId, RoomId, RoomRateSnapshot, ReservationFeeSnapshot)
                                  VALUES
                                  (@reservationId, @roomId, @rate, @fee)",
                                connection, transaction))
                            {
                                roomInsert.Parameters.Add("@reservationId", SqlDbType.Int).Value = newId;
                                roomInsert.Parameters.Add("@roomId", SqlDbType.Int).Value = room.RoomId;

                                SqlParameter rate = roomInsert.Parameters.Add("@rate", SqlDbType.Decimal);
                                rate.Precision = 18;
                                rate.Scale = 2;
                                rate.Value = room.RoomRate;

                                SqlParameter roomFee = roomInsert.Parameters.Add("@fee", SqlDbType.Decimal);
                                roomFee.Precision = 18;
                                roomFee.Scale = 2;
                                roomFee.Value = room.RoomId == confirmedRooms[0].RoomId ? totalReservationFee : 0m;

                                roomInsert.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return newId;
                    }
                    catch
                    {
                        try { transaction.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        private static AvailableRoomInfo LoadAndLockRoom(
            SqlConnection connection,
            SqlTransaction transaction,
            int roomId)
        {
            using (SqlCommand read = new SqlCommand(
                @"SELECT RoomId, RoomNumber, RoomType, RoomRate,
                         RoomCapacity, ReservationFee, RoomStatus,BedCount,SizeSqm,Description
                  FROM dbo.Rooms WITH (UPDLOCK, HOLDLOCK)
                  WHERE RoomId = @roomId AND IsActive=1
                    AND EXISTS(SELECT 1 FROM dbo.RoomTypes t WHERE t.TypeName=dbo.Rooms.RoomType AND t.IsActive=1)", connection, transaction))
            {
                read.Parameters.Add("@roomId", SqlDbType.Int).Value = roomId;

                using (SqlDataReader reader = read.ExecuteReader())
                {
                    if (!reader.Read()) return null;

                    string status = Convert.ToString(reader["RoomStatus"]);
                    if (!string.Equals(status, "Available",
                        StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException(
                            "Room " + Convert.ToString(reader["RoomNumber"]) +
                            " is not currently available.");

                    return new AvailableRoomInfo
                    {
                        RoomId = Convert.ToInt32(reader["RoomId"]),
                        RoomNumber = Convert.ToString(reader["RoomNumber"]),
                        RoomType = Convert.ToString(reader["RoomType"]),
                        RoomRate = Convert.ToDecimal(reader["RoomRate"]),
                        RoomCapacity = reader["RoomCapacity"] == DBNull.Value
                            ? (int?)null : Convert.ToInt32(reader["RoomCapacity"]),
                        ReservationFee = reader["ReservationFee"] == DBNull.Value
                            ? (decimal?)null : Convert.ToDecimal(reader["ReservationFee"]),
                        BedCount=reader["BedCount"]==DBNull.Value?0:Convert.ToInt32(reader["BedCount"]),
                        SizeSqm=reader["SizeSqm"]==DBNull.Value?0:Convert.ToInt32(reader["SizeSqm"]),
                        Description=Convert.ToString(reader["Description"])
                    };
                }
            }
        }

        private static bool RoomHasConflict(
            SqlConnection connection,
            SqlTransaction transaction,
            int roomId,
            DateTime checkIn,
            DateTime checkOut)
        {
            using (SqlCommand conflict = new SqlCommand(
                @"SELECT COUNT(*)
                  FROM dbo.Reservations r WITH (UPDLOCK, HOLDLOCK)
                  WHERE r.ReservationStatus IN ('Pending','Confirmed','Checked In')
                    AND (r.CheckInDate < CAST(@checkOut AS date) OR (r.CheckInDate = CAST(@checkOut AS date) AND r.CheckInTime < CAST(@checkOut AS time)))
                    AND (r.CheckOutDate > CAST(@checkIn AS date) OR (r.CheckOutDate = CAST(@checkIn AS date) AND r.CheckOutTime > CAST(@checkIn AS time)))
                    AND
                    (
                        EXISTS
                        (
                            SELECT 1
                            FROM dbo.ReservationRooms rr
                            WHERE rr.ReservationId = r.ReservationId
                              AND rr.RoomId = @roomId
                        )
                        OR
                        (
                            NOT EXISTS
                            (
                                SELECT 1
                                FROM dbo.ReservationRooms rr2
                                WHERE rr2.ReservationId = r.ReservationId
                            )
                            AND r.RoomId = @roomId
                        )
                    )", connection, transaction))
            {
                conflict.Parameters.Add("@roomId", SqlDbType.Int).Value = roomId;
                conflict.Parameters.Add("@checkIn", SqlDbType.DateTime2).Value = checkIn;
                conflict.Parameters.Add("@checkOut", SqlDbType.DateTime2).Value = checkOut;
                return Convert.ToInt32(conflict.ExecuteScalar()) > 0;
            }
        }

        private static object NullIfEmpty(string text)
        {
            return string.IsNullOrWhiteSpace(text)
                ? (object)DBNull.Value : text.Trim();
        }
    }
}
