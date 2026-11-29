using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace Motor_Vehicle_Fitness_System
{
    /// <summary>
    /// Summary description for FitnessService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]

    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    public class FitnessService : System.Web.Services.WebService
    {

        // Mock database representing vehicle fitness records private static readonly List (FOR TESTING PURPOSES)
        private static readonly List<FitnessRecord> MockDatabase = new List<FitnessRecord>
        {
            new FitnessRecord("CHASSIS123456789", true, DateTime.Now.AddMonths(6)), // Valid (expires in 6 months)
            new FitnessRecord("CHASSIS987654321", false, DateTime.Now.AddMonths(-2)), // Expired (expired 2 months ago)
            new FitnessRecord("CHASSIS555555555", true, DateTime.Now.AddDays(10)) // Valid (expires in 10 days)
        };


        [WebMethod(Description = "Checks whether a vehicle's fitness certificate is current and valid by chassis number.")]
        public FitnessResult CheckFitnessStatus(string chassisNumber)
        {
            // Validate input parameter
            if (string.IsNullOrWhiteSpace(chassisNumber))
            {
                return new FitnessResult(chassisNumber, false, "Invalid Input", null, "Chassis number must be provided.");
            }

            string cleanChassis = chassisNumber.Trim().ToUpper();

            // Search mock database for matching chassis number
            var record = MockDatabase.FirstOrDefault(v => v.ChassisNumber.Equals(cleanChassis, StringComparison.OrdinalIgnoreCase));

            if (record == null)
            { // Case 1: Chassis Number not registered in system
                return new FitnessResult(cleanChassis, false, "Not Found", null, "No fitness record found for this chassis number.");
            }
            // Check if current date is before expiration date
            if (DateTime.Now <= record.ExpiryDate)
            {
                // Case 2: Fitness is active and valid
                return new FitnessResult(cleanChassis, true, "Active", record.ExpiryDate, $"Vehicle fitness is valid until {record.ExpiryDate:yyyy-MM-dd}.");
            }

            else
            {
                // Case 3: Fitness has expired
                return new FitnessResult(cleanChassis, false, "Expired", record.ExpiryDate, $"Vehicle fitness expired on {record.ExpiryDate:yyyy-MM-dd}. Inspection required." );
            }


        }

        //HELPER INTERNAL CLASS REP. DBASE RECORDS

        private class FitnessRecord
        { 
            public string ChassisNumber { get; set; }
            public bool IsActive { get; set; }
            public DateTime ExpiryDate { get; set; }


            public FitnessRecord(string chassisNumber, bool isActive, DateTime expiryDate)
            {
                ChassisNumber = chassisNumber;
                IsActive = isActive;
                ExpiryDate = expiryDate;
            }
        }


    }
}
