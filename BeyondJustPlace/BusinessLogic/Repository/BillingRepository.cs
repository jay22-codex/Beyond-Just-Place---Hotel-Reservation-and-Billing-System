using System;
using System.Data.SqlClient;
using Model;

namespace BusinessLogic.Repository
{
    public class BillingRepository
    {
        private readonly string connectionString = DatabaseConfig.ConnectionString;

        public BillingInfo SearchGuest(string guestName)
        {
            return new FrontDeskOperationsService().GetCheckedInBilling(guestName);
        }

        public bool IsPaid(int reservationId)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"SELECT COUNT(*)
                      FROM dbo.Payments
                      WHERE ReservationId = @reservationId
                      AND PaymentStatus = 'Paid'";

                SqlCommand command =
                    new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@reservationId",
                    reservationId);

                int count =
                    Convert.ToInt32(
                        command.ExecuteScalar());

                return count > 0;
            }
        }

        public void SavePayment(int reservationId, decimal amount, string paymentMethod)
        {
            // Legacy callers must obey the same date and transaction rules.
            // No direct INSERT or UPDATE of checkout status here.
            FrontDeskOperationsService operations = new FrontDeskOperationsService();
            BillingInfo current = operations.GetCheckedInBillingByReservationId(reservationId);
            if (current == null)
                throw new InvalidOperationException("Reservation is not checked in or was already paid.");
            if (!current.CheckOutDate.HasValue)
                throw new InvalidOperationException("Checkout date is missing on the booking.");
            FrontDeskOperationsService.RequireScheduledCheckoutDate(
                current.CheckOutDate.Value, DateTime.Today);
            if (amount != current.TotalBill)
                throw new InvalidOperationException("The bill amount has changed. Reload the billing record.");
            operations.CompleteCheckout(current, paymentMethod, amount, "Front Desk");
        }

    }
}