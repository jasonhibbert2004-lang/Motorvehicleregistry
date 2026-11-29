using System;
using System.Configuration;
using System.Data.SqlClient;
using Microsoft.AspNet.Identity;

namespace MotorVehicleRegistration
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Only logged-in users can access the dashboard.
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Account/Login");
                return;
            }

            if (!IsPostBack)
                LoadDashboard();
        }

        private void LoadDashboard()
        {
            string userId = User.Identity.GetUserId();

            string connectionString =
                ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            // Count the user's vehicles and check their registration expiry dates.
            string query = @"
                SELECT
                    COUNT(*) AS VehicleCount,
                    ISNULL(SUM(CASE
                        WHEN v.RegistrationExpiryDate >= CAST(GETDATE() AS DATE)
                        THEN 1 ELSE 0 END), 0) AS ActiveCount,
                    ISNULL(SUM(CASE
                        WHEN v.RegistrationExpiryDate >= CAST(GETDATE() AS DATE)
                        AND v.RegistrationExpiryDate <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE))
                        THEN 1 ELSE 0 END), 0) AS ExpiringCount
                FROM dbo.UserVehicles uv
                INNER JOIN dbo.Vehicles v ON uv.VehicleId = v.VehicleId
                WHERE uv.UserId = @UserId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblVehicleCount.Text = reader["VehicleCount"].ToString();
                        lblActiveCount.Text = reader["ActiveCount"].ToString();
                        lblExpiringCount.Text = reader["ExpiringCount"].ToString();
                    }
                }
            }
        }
    }
}
