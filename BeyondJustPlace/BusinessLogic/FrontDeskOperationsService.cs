using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Model;

namespace BusinessLogic
{
    public class FrontDeskOperationsService
    {
        private readonly string connectionString = DatabaseConfig.ConnectionString;

        public DataTable SearchCheckIn(string keyword)
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                @"SELECT r.ReservationId,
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
                  INNER JOIN dbo.Guests g ON g.GuestId = r.GuestId
                  INNER JOIN dbo.Rooms rm ON rm.RoomId = r.RoomId
                  WHERE g.GuestName LIKE @guestName
                    AND g.IsActive = 1
                    AND r.ReservationStatus IN ('Pending','Confirmed')
                  ORDER BY r.CheckInDate, r.ReservationId", connection))
            {
                command.Parameters.Add("@guestName", SqlDbType.NVarChar, 255).Value =
                    "%" + (keyword ?? "").Trim() + "%";

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    adapter.Fill(table);
            }

            return table;
        }

        public bool CheckIn(int reservationId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                @"UPDATE dbo.Reservations
                  SET ReservationStatus = 'Checked In',KeysIssued=1
                  WHERE ReservationId = @reservationId
                    AND ReservationStatus='Confirmed'
                    AND IdentityChecked=1
                    AND (CheckInDate < CONVERT(date,SYSDATETIME())
                      OR (CheckInDate=CONVERT(date,SYSDATETIME())
                          AND CheckInTime<=CONVERT(time,SYSDATETIME())))
                    AND (CheckOutDate > CONVERT(date,SYSDATETIME())
                      OR (CheckOutDate=CONVERT(date,SYSDATETIME())
                          AND CheckOutTime>CONVERT(time,SYSDATETIME())))
                    AND EXISTS(SELECT 1 FROM dbo.Guests g
                               WHERE g.GuestId=dbo.Reservations.GuestId AND g.IsActive=1)", connection))
            {
                command.Parameters.Add("@reservationId", SqlDbType.Int).Value = reservationId;
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        public DataTable GetAvailableRooms(DateTime checkIn, DateTime checkOut, string roomType)
        {
            if (checkOut <= checkIn)
                throw new InvalidOperationException("Check-out must be later than check-in.");

            DataTable table = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                @"SELECT rm.RoomId, rm.RoomNumber, rm.RoomType, rm.RoomRate,
                         'Available' AS RoomStatus
                  FROM dbo.Rooms rm
                  WHERE rm.RoomType = @roomType
                    AND ISNULL(rm.RoomStatus, N'Available') = N'Available'
                    AND rm.IsActive=1
                    AND EXISTS (SELECT 1 FROM dbo.RoomTypes t WHERE t.TypeName=rm.RoomType AND t.IsActive=1)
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
                command.Parameters.Add("@roomType", SqlDbType.NVarChar, 100).Value =
                    (roomType ?? "").Trim();
                command.Parameters.Add("@checkIn", SqlDbType.DateTime2).Value = checkIn;
                command.Parameters.Add("@checkOut", SqlDbType.DateTime2).Value = checkOut;

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    adapter.Fill(table);
            }

            return table;
        }

        public BillingInfo GetCheckedInBilling(string keyword)
        {
            string query = (keyword ?? "").Trim();
            if (query.Length == 0)
                throw new InvalidOperationException("Enter a guest name or booking ID.");

            string idText = query;
            bool explicitId = false;
            if (idText.StartsWith("#", StringComparison.Ordinal))
            {
                explicitId = true;
                idText = idText.Substring(1).Trim();
            }
            if (idText.StartsWith("BJP-R", StringComparison.OrdinalIgnoreCase))
            {
                explicitId = true;
                idText = idText.Substring(5).Trim();
            }
            bool digitsOnly = idText.Length > 0 && idText.All(c => c >= '0' && c <= '9');
            if (explicitId || digitsOnly)
            {
                int reservationId;
                if (!digitsOnly || !int.TryParse(idText, out reservationId) || reservationId <= 0)
                    throw new InvalidOperationException("Enter a valid booking ID, such as #10003 or BJP-R010003.");
                return GetCheckedInBillingByReservationId(reservationId);
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                @"SELECT TOP 11 r.ReservationId, g.GuestName
                  FROM dbo.Reservations r
                  INNER JOIN dbo.Guests g ON g.GuestId = r.GuestId
                  WHERE g.GuestName LIKE @guestName
                    AND g.IsActive = 1
                    AND r.ReservationStatus = 'Checked In'
                  ORDER BY r.ReservationId DESC", connection))
            {
                command.Parameters.Add("@guestName", SqlDbType.NVarChar, 260).Value =
                    "%" + query + "%";
                connection.Open();

                List<int> ids = new List<int>();
                List<string> matches = new List<string>();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["ReservationId"]);
                        ids.Add(id);
                        if (matches.Count < 10)
                            matches.Add("#" + id + " - " + Convert.ToString(reader["GuestName"]));
                    }
                }

                if (ids.Count == 0) return null;
                if (ids.Count > 1)
                    throw new InvalidOperationException(
                        "More than one checked-in reservation matched. Search by the exact booking ID.\n\n" +
                        string.Join("\n", matches) + (ids.Count > 10 ? "\nMore matches exist." : ""));

                return LoadBilling(connection, ids[0]);
            }
        }

        public BillingInfo GetCheckedInBillingByReservationId(int reservationId)
        {
            if (reservationId <= 0)
                throw new InvalidOperationException("Enter a valid reservation ID.");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                return LoadBilling(connection, reservationId);
            }
        }

        // The scheduled checkout date is a hard business rule, not just a UI restriction.
        public static void RequireScheduledCheckoutDate(DateTime scheduledDate, DateTime currentDate)
        {
            if (scheduledDate.Date == currentDate.Date) return;
            string when = scheduledDate.Date > currentDate.Date ? "too early" : "past the scheduled date";
            throw new InvalidOperationException(
                "Checkout is blocked because today is " + when + ".\n" +
                "Scheduled checkout: " + scheduledDate.ToString("MMM dd, yyyy h:mm tt") + "\n" +
                "Today: " + currentDate.ToString("MMM dd, yyyy") + ".\n" +
                "Contact Admin to formally change the booking dates if an adjustment is needed.");
        }

        public void CompleteCheckout(BillingInfo billing, string method)
        {
            if (billing == null)
                throw new InvalidOperationException("Select a checked-in guest first.");

            CompleteCheckout(billing, method, billing.TotalBill, "Front Desk");
        }

        public PaymentReceiptInfo CompleteCheckout(
            BillingInfo billing,
            string method,
            decimal amountReceived,
            string processedBy,
            string paymentReference = null)
        {
            if (billing == null)
                throw new InvalidOperationException("Select a checked-in guest first.");

            if (!billing.CheckOutDate.HasValue)
                throw new InvalidOperationException("Scheduled checkout date is missing. Reload the booking.");
            RequireScheduledCheckoutDate(billing.CheckOutDate.Value, DateTime.Today);

            if (method != "Cash" && method != "GCash" && method != "Card")
                throw new InvalidOperationException("Select Cash, GCash, or Card.");

            if (amountReceived < billing.TotalBill)
                throw new InvalidOperationException(
                    "Amount received must cover the total bill.");

            paymentReference = (paymentReference ?? "").Trim();
            if (method == "GCash" && (paymentReference.Length < 6 || paymentReference.Length > 100))
                throw new InvalidOperationException("Enter the verified GCash receipt reference number.");

            decimal changeAmount = method == "Cash"
                ? Math.Max(0m, amountReceived - billing.TotalBill)
                : 0m;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        decimal total;

                        using (SqlCommand read = new SqlCommand(
                            @"SELECT r.CheckInDate,
                                     r.CheckOutDate, r.CheckInTime, r.CheckOutTime,
                                     COALESCE(
                                         (SELECT SUM(rr.RoomRateSnapshot)
                                          FROM dbo.ReservationRooms rr
                                          WHERE rr.ReservationId = r.ReservationId),
                                         rm.RoomRate) AS TotalNightlyRate,
                                     ISNULL((SELECT SUM(rs.Quantity*rs.UnitPrice)
                                             FROM dbo.ReservationServices rs WHERE rs.ReservationId=r.ReservationId),0) AS ServiceTotal,
                                     r.ReservationFeeStatus,
                                     CASE WHEN r.ReservationFeeStatus=N'Paid' THEN ISNULL(r.ReservationFeeAmount,0) ELSE 0 END AS DepositPaid
                              FROM dbo.Reservations r WITH (UPDLOCK, HOLDLOCK)
                              INNER JOIN dbo.Rooms rm ON rm.RoomId = r.RoomId
                              WHERE r.ReservationId = @id
                                AND r.ReservationStatus = 'Checked In'
                                AND NOT EXISTS
                                (
                                    SELECT 1
                                    FROM dbo.Payments p
                                    WHERE p.ReservationId = r.ReservationId
                                      AND p.PaymentStatus = 'Paid'
                                )", connection, transaction))
                        {
                            read.Parameters.Add("@id", SqlDbType.Int).Value = billing.ReservationId;

                            using (SqlDataReader reader = read.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new InvalidOperationException(
                                        "This reservation is no longer checked in, or is already paid.");

                                if (Convert.ToString(reader["ReservationFeeStatus"]) == "Awaiting Verification")
                                    throw new InvalidOperationException("Verify the submitted reservation fee in Billing before checkout to avoid charging it twice.");
                                if (Convert.ToDecimal(reader["DepositPaid"]) != billing.DepositPaid)
                                    throw new InvalidOperationException("Reservation fee payment has changed. Reload billing before collecting payment.");
                                decimal nightlyRate =
                                    Convert.ToDecimal(reader["TotalNightlyRate"]);
                                DateTime start = Convert.ToDateTime(reader["CheckInDate"]);
                                DateTime end = Convert.ToDateTime(reader["CheckOutDate"]).Date.Add((TimeSpan)reader["CheckOutTime"]);
                                // Recheck the real SQL booking date while holding the row lock.
                                RequireScheduledCheckoutDate(end, DateTime.Today);
                                total = Math.Max(0m,nightlyRate * Math.Max(1, (end.Date - start.Date).Days)
                                    + Convert.ToDecimal(reader["ServiceTotal"])
                                    - Convert.ToDecimal(reader["DepositPaid"]));
                            }
                        }

                        if (total != billing.TotalBill)
                            throw new InvalidOperationException(
                                "The billing amount has changed. Search the guest again.");

                        if (method == "GCash")
                        {
                            using (SqlCommand existingRef = new SqlCommand(
                                "SELECT COUNT(*) FROM dbo.Reservations WHERE ReservationFeeReference=@reference",
                                connection, transaction))
                            {
                                existingRef.Parameters.Add("@reference", SqlDbType.NVarChar, 100).Value = paymentReference;
                                if (Convert.ToInt32(existingRef.ExecuteScalar()) > 0)
                                    throw new InvalidOperationException(
                                        "This GCash receipt reference is already used for a reservation deposit.");
                            }
                        }

                        PaymentReceiptInfo receipt;

                        using (SqlCommand payment = new SqlCommand(
                            @"INSERT INTO dbo.Payments
                              (ReservationId, PaymentAmount, PaymentMethod, PaymentStatus,
                               AmountReceived, ChangeAmount, ProcessedBy, PaymentReference)
                              OUTPUT INSERTED.PaymentId, INSERTED.PaymentDate
                              VALUES
                              (@id, @amount, @method, 'Paid',
                               @received, @change, @processedBy, @reference)",
                            connection, transaction))
                        {
                            payment.Parameters.Add("@id", SqlDbType.Int).Value = billing.ReservationId;

                            SqlParameter amount = payment.Parameters.Add("@amount", SqlDbType.Decimal);
                            amount.Precision = 18;
                            amount.Scale = 2;
                            amount.Value = total;

                            payment.Parameters.Add("@method", SqlDbType.NVarChar, 30).Value = method;

                            SqlParameter received = payment.Parameters.Add("@received", SqlDbType.Decimal);
                            received.Precision = 18;
                            received.Scale = 2;
                            received.Value = amountReceived;

                            SqlParameter change = payment.Parameters.Add("@change", SqlDbType.Decimal);
                            change.Precision = 18;
                            change.Scale = 2;
                            change.Value = changeAmount;

                            string staff = string.IsNullOrWhiteSpace(processedBy)
                                ? "Front Desk" : processedBy.Trim();

                            payment.Parameters.Add("@processedBy", SqlDbType.NVarChar, 100).Value = staff;
                            payment.Parameters.Add("@reference", SqlDbType.NVarChar, 100).Value =
                                paymentReference.Length == 0 ? (object)DBNull.Value : paymentReference;

                            using (SqlDataReader paymentReader = payment.ExecuteReader())
                            {
                                if (!paymentReader.Read())
                                    throw new InvalidOperationException(
                                        "Payment could not be recorded.");

                                receipt = new PaymentReceiptInfo
                                {
                                    PaymentId = Convert.ToInt32(paymentReader["PaymentId"]),
                                    PaymentDate = Convert.ToDateTime(paymentReader["PaymentDate"]),
                                    PaymentAmount = total,
                                    AmountReceived = amountReceived,
                                    ChangeAmount = changeAmount,
                                    PaymentMethod = method,
                                    PaymentStatus = "Paid",
                                    ProcessedBy = staff,
                                    ReferenceNumber = paymentReference
                                };
                            }
                        }

                        using (SqlCommand update = new SqlCommand(
                            @"UPDATE dbo.Reservations
                              SET ReservationStatus = 'Checked Out'
                              WHERE ReservationId = @id
                                AND ReservationStatus = 'Checked In'
                                AND CheckOutDate = CONVERT(date, SYSDATETIME())",
                            connection, transaction))
                        {
                            update.Parameters.Add("@id", SqlDbType.Int).Value = billing.ReservationId;
                            if (update.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException(
                                    "Checkout could not update the reservation.");
                        }

                        AuditTrail.Record(connection,transaction,processedBy,
                            "Complete checkout and payment","Reservations",billing.ReservationId,
                            "Method: "+method+"; Amount PHP "+total.ToString("N2")+
                            "; receipt/payment ID: "+receipt.PaymentId);
                        transaction.Commit();
                        return receipt;
                    }
                    catch
                    {
                        try { transaction.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        private static BillingInfo LoadBilling(SqlConnection connection, int reservationId)
        {
            int primaryRoomId;
            BillingInfo billing;

            using (SqlCommand command = new SqlCommand(
                @"SELECT r.ReservationId,
                         r.RoomId,
                         r.CheckInDate,
                         r.CheckOutDate,
                         r.CheckInTime, r.CheckOutTime,
                         r.NumberOfGuests,
                         r.Adults,
                         r.Children,
                         r.RoomCount,
                         r.SpecialRequest,
                         r.ReservationStatus,
                         g.GuestName,
                         g.ContactNumber,
                         g.Email,
                         g.HomeAddress,
                         g.IdType,
                         g.IdNumber,
                         r.ReservationFeeAmount,
                         r.ReservationFeeStatus, r.ReservationFeePaymentMethod, r.ReservationFeeReference
                  FROM dbo.Reservations r
                  INNER JOIN dbo.Guests g ON g.GuestId = r.GuestId
                  WHERE r.ReservationId = @id
                    AND r.ReservationStatus = 'Checked In'", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = reservationId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;

                    DateTime arrival = Convert.ToDateTime(reader["CheckInDate"]).Date
                        .Add((TimeSpan)reader["CheckInTime"]);
                    DateTime departure = Convert.ToDateTime(reader["CheckOutDate"]).Date
                        .Add((TimeSpan)reader["CheckOutTime"]);

                    billing = new BillingInfo
                    {
                        ReservationId = Convert.ToInt32(reader["ReservationId"]),
                        GuestName = Convert.ToString(reader["GuestName"]),
                        GuestContactNumber = Convert.ToString(reader["ContactNumber"]),
                        GuestEmail = Convert.ToString(reader["Email"]),
                        GuestAddress = Convert.ToString(reader["HomeAddress"]),
                        GuestIdType = Convert.ToString(reader["IdType"]),
                        GuestIdNumber = Convert.ToString(reader["IdNumber"]),
                        ReservationFeeAmount = reader["ReservationFeeAmount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["ReservationFeeAmount"]),
                        ReservationFeeStatus = Convert.ToString(reader["ReservationFeeStatus"]),
                        ReservationFeeMethod = Convert.ToString(reader["ReservationFeePaymentMethod"]),
                        ReservationFeeReference = Convert.ToString(reader["ReservationFeeReference"]),
                        DepositPaid = Convert.ToString(reader["ReservationFeeStatus"])=="Paid"
                            ? (reader["ReservationFeeAmount"]==DBNull.Value?0m:Convert.ToDecimal(reader["ReservationFeeAmount"]))
                            : 0m,
                        CheckInDate = arrival,
                        CheckOutDate = departure,
                        StayDays = Math.Max(1, (departure.Date - arrival.Date).Days),
                        RoomCount = Convert.ToInt32(reader["RoomCount"]),
                        NumberOfGuests = Convert.ToInt32(reader["NumberOfGuests"]),
                        Adults = Convert.ToInt32(reader["Adults"]),
                        Children = Convert.ToInt32(reader["Children"]),
                        SpecialRequest = Convert.ToString(reader["SpecialRequest"]),
                        ReservationStatus = Convert.ToString(reader["ReservationStatus"])
                    };

                    primaryRoomId = Convert.ToInt32(reader["RoomId"]);
                }
            }

            List<string> roomNumbers = new List<string>();
            List<string> roomTypes = new List<string>();
            decimal totalNightlyRate = 0m;

            using (SqlCommand roomCommand = new SqlCommand(
                @"SELECT rm.RoomNumber,
                         rm.RoomType,
                         rr.RoomRateSnapshot
                  FROM dbo.ReservationRooms rr
                  INNER JOIN dbo.Rooms rm ON rm.RoomId = rr.RoomId
                  WHERE rr.ReservationId = @id
                  ORDER BY rm.RoomNumber", connection))
            {
                roomCommand.Parameters.Add("@id", SqlDbType.Int).Value = reservationId;

                using (SqlDataReader reader = roomCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roomNumbers.Add(Convert.ToString(reader["RoomNumber"]));
                        string type = Convert.ToString(reader["RoomType"]);
                        if (!roomTypes.Contains(type)) roomTypes.Add(type);
                        totalNightlyRate += Convert.ToDecimal(reader["RoomRateSnapshot"]);
                    }
                }
            }

            // Backward compatibility for a reservation created before ReservationRooms existed.
            if (roomNumbers.Count == 0)
            {
                using (SqlCommand fallback = new SqlCommand(
                    @"SELECT RoomNumber, RoomType, RoomRate
                      FROM dbo.Rooms
                      WHERE RoomId = @roomId", connection))
                {
                    fallback.Parameters.Add("@roomId", SqlDbType.Int).Value = primaryRoomId;
                    using (SqlDataReader reader = fallback.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            roomNumbers.Add(Convert.ToString(reader["RoomNumber"]));
                            roomTypes.Add(Convert.ToString(reader["RoomType"]));
                            totalNightlyRate = Convert.ToDecimal(reader["RoomRate"]);
                        }
                    }
                }
            }

            billing.RoomCount = roomNumbers.Count;
            billing.RoomNumber = string.Join(", ", roomNumbers.ToArray());
            billing.RoomType = string.Join(", ", roomTypes.ToArray());
            billing.RoomRate = totalNightlyRate;
            billing.RoomCharges = totalNightlyRate * billing.StayDays;
            using (SqlCommand services = new SqlCommand(
                "SELECT ISNULL(SUM(Quantity * UnitPrice),0) FROM dbo.ReservationServices WHERE ReservationId=@id",connection))
            {
                services.Parameters.Add("@id",SqlDbType.Int).Value=reservationId;
                billing.OtherCharges=Convert.ToDecimal(services.ExecuteScalar());
            }
            billing.TotalBill=Math.Max(0m,billing.RoomCharges+billing.OtherCharges-billing.DepositPaid);

            return billing;
        }
    }
}
