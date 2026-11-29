using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNet.Identity;

namespace MotorVehicleRegistration
{
    public partial class MyVehicles : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Account/Login");
                return;
            }

            if (!IsPostBack)
                LoadVehicles();
        }

        private void LoadVehicles()
        {
            string userId = User.Identity.GetUserId();

            string connectionString =
                ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            string query = @"
                SELECT v.RegistrationNumber, v.Make, v.Model,
                       v.ModelYear, v.RegistrationExpiryDate
                FROM dbo.Vehicles v
                INNER JOIN dbo.UserVehicles uv ON v.VehicleId = uv.VehicleId
                WHERE uv.UserId = @UserId
                ORDER BY v.RegistrationNumber";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    DataTable vehicles = new DataTable();
                    adapter.Fill(vehicles);
                    gvVehicles.DataSource = vehicles;
                    gvVehicles.DataBind();
                }
            }
        }
    }
}
