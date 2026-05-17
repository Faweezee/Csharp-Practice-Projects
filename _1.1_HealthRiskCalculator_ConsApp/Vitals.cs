using System;
using System.Collections.Generic;
using System.Text;

namespace _1._1_HealthRiskCalculator_ConsApp
{
    internal class Vitals
    {
        public int HeartRate { get; set; } // Beats per minute
        public decimal Temperature { get; set; } // In Celsius
        public int SystolicBp { get; set; } // The top blood pressure number
        public int DiastolicBp { get; set; } // The bottom blood pressure number

        public void SetVitals(int hr, decimal temp, int sysBp, int DiasBp)
        {
            HeartRate = hr;
            Temperature = temp;
            SystolicBp = sysBp;
            DiastolicBp = DiasBp;
        }
    }
}
