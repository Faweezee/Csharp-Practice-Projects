using System;
using System.Collections.Generic;
using System.Text;

namespace _1._1_HealthRiskCalculator_ConsApp
{
    internal class Patient
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public int Age { get; private set; }
        public Vitals CurrentVitals { get; set; }
        public int RiskScore { get; private set; }

        public Patient(string name, int age = 0)
        {
            Id = Guid.NewGuid().ToString().Substring(0, 5); // Generates a random 6-character ID
            Name = name;
            Age = age;
            RiskScore = 0; // Default to 0 until vitals are added and calculated
            CurrentVitals = new Vitals();
        }

        public void CalculateRiskScore()
        {
            RiskScore = 0;
            if (CurrentVitals == null) 
                return;

            if (CurrentVitals.Temperature > 39.0m)
                RiskScore += 3;
            else if (CurrentVitals.Temperature > 37.5m)
                RiskScore += 1;
            else if (CurrentVitals.Temperature < 35.0m)
                RiskScore += 3;

            if (CurrentVitals.HeartRate > 120)
                RiskScore += 3;
            else if (CurrentVitals.HeartRate > 100)
                RiskScore += 1;
            else if (CurrentVitals.HeartRate < 50)
                RiskScore += 3;

            if (Age > 65)
                RiskScore += 1;

            if (CurrentVitals.SystolicBp > 160 || CurrentVitals.DiastolicBp > 100)
                RiskScore += 3;
            if (CurrentVitals.SystolicBp < 90)
                RiskScore += 3;
        }
    }
}
