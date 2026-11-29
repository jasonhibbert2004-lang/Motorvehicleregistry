using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Motor_Vehicle_Fitness_System
{
    [Serializable]
    public class FitnessResult
    {
        //This class will retun the fitness status to the main webaite//
        public string ChassisNumber { get; set; }
        public bool IsFit { get; set; } // True if fitness is up to date, False otherwise
        public string Status { get; set; } // e.g., "Valid", "Expired", "Not Found"
        public DateTime? ExpiryDate { get; set; } // Fitness certificate expiry date
        public string Message { get; set; } // Descriptive status message

        public FitnessResult() { } 

        public FitnessResult(string chassisNumber, bool isFit, string status, DateTime? expiryDate, string message) 
        { 
            ChassisNumber = chassisNumber; IsFit = isFit; Status = status; ExpiryDate = expiryDate; Message = message; 
        }
    }
}