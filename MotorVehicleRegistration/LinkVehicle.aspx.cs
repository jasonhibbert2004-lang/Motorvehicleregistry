
using System;
using System.Configuration;
using System.Data.SqlClient;
using Microsoft.AspNet.Identity;

namespace MotorVehicleRegistration
{
    public partial class LinkVehicle : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Account/Login");
                return;
            }
        }

        protected void btnLinkVehicle_Click(object sender, EventArgs e)
        {
            string registration = txtRegistrationNumber.Text.Trim()
                .Replace(" ", "").Replace("-", "").ToUpper();

            string chassis = txtChassisNumber.Text.Trim().ToUpper();
            string userId = User.Identity.GetUserId();

            if (string.IsNullOrWhiteSpace(registration) ||
                string.IsNullOrWhiteSpace(chassis))
            {
                ShowMessage("Please enter both vehicle details.", false);
                return;
            }

            string connectionString =
                ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Find a vehicle matching both supplied details.
                string query = @"
                    SELECT VehicleId
                    FROM dbo.Vehicles
                    WHERE REPLACE(REPLACE(UPPER(RegistrationNumber), ' ', ''), '-', '') = @Registration
                    AND UPPER(ChassisNumber) = @Chassis";

                int vehicleId;

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Registration", registration);
                    command.Parameters.AddWithValue("@Chassis", chassis);

                    object result = command.ExecuteScalar();

                    if (result == null)
                    {
                        ShowMessage("Vehicle details were not found. Please check and try again.", false);
                        return;
                    }

                    vehicleId = Convert.ToInt32(result);
                }

                // Check whether the vehicle is already linked to an account.
                string checkQuery = @"
                    SELECT UserId
                    FROM dbo.UserVehicles
                    WHERE VehicleId = @VehicleId";

                using (SqlCommand command = new SqlCommand(checkQuery, connection))
                {
                    command.Parameters.AddWithValue("@VehicleId", vehicleId);

                    object linkedUser = command.ExecuteScalar();

                    if (linkedUser != null)
                    {
                        if (linkedUser.ToString() == userId)
                            ShowMessage("This vehicle is already linked to your account.", false);
                        else
                            ShowMessage("This vehicle is already linked to another account.", false);

                        return;
                    }
                }

                // Link the vehicle to the currently logged-in user.
                string insertQuery = @"
                    INSERT INTO dbo.UserVehicles (UserId, VehicleId)
                    VALUES (@UserId, @VehicleId)";

                using (SqlCommand command = new SqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@VehicleId", vehicleId);
                    command.ExecuteNonQuery();
                }

                ShowMessage("Vehicle successfully linked to your account!", true);
            }
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = success
                ? "text-success fw-bold"
                : "text-danger fw-bold";
        }
    }
}
