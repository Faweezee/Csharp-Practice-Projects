using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace _1._1_HealthRiskCalculator_ConsApp
{
    internal class AppManager
    {
        private string filePath = @"C:\Users\USER\Desktop\C# Projects\_1.1_HealthRiskCalculator_ConsApp\patients.json";
        private List<Patient> patients = new List<Patient>();
        public string title = "====================   Health Risk Calculator   ====================\n\n";
        public string command = """
               ENTER A NUMBER :
               1. ADD patient
               2. RECORD vitals
               3. DELETE patient
               4. VIEW triage board
               5. GET patient (by ID)
               6. IMPORT web patients
               0. SAVE & EXIT.
               INPUT:   
               """;
        ApiService apiService = new ApiService();

        public AppManager()
        {
            LoadData();
        }

        public void AddPatient()
        {
            Console.Clear();
            Console.WriteLine("\t\tNEW PATIENT DETAILS:");
            Console.Write("PATIENT NAME:\t");
            string name = Console.ReadLine();
            bool canGoOn = false;
            int age = 0;
            while (!canGoOn)
            {
                try
                {
                    Console.Write("PATIENT AGE:\t");
                    age = Int32.Parse(Console.ReadLine());
                    if (age <= 0)
                        throw new Exception("AGE LESS THAN OR EQUAL 0");
                    canGoOn = true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("PLEASE INPUT A VALID NUMBER ABOVE 0 AS THE AGE");
                    canGoOn = false;
                }
            }
            Patient patient = new Patient(name, age);
            patients.Add(patient);
            Console.WriteLine("PATIENT SUCCESSFULLY CREATED");
        }
        public void RecordVitals()
        {
            Console.WriteLine("\t\t PATIENT VITALS:");
            Console.Write("PATIENT ID:\t");
            string id = Console.ReadLine();
            Patient patient = null;
            try
            {
                patient = patients.Find(patient => patient.Id.ToUpper() == id.ToUpper());
                if (patient == null)
                    throw new Exception("PATIENT DOES NOT EXIST");
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("TERMINATING CURRENT SEQUENCE");
                return;
            }

            bool canGoOn = false;
            int HeartRate  = 0;
            decimal Temperature = 0.0m;
            int SystolicBp = 0;
            int DiastolicBp = 0;
            while (!canGoOn)
            {
                try
                {

                    Console.Write("PATIENT HEART RATE:\t");
                    HeartRate = Int32.Parse(Console.ReadLine());
                    if (HeartRate <= 0)
                        throw new Exception("VALUE LESS THAN OR EQUAL 0");
                    canGoOn = true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("PLEASE INPUT A VALID POSITIVE INTEGER");
                    canGoOn = false;
                }
            }

            canGoOn = false;
            while (!canGoOn)
            {
                try
                {

                    Console.Write("PATIENT TEMPERATURE:\t");
                    Temperature = Decimal.Parse(Console.ReadLine());
                    canGoOn = true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("PLEASE INPUT A VALID INTEGER");
                    canGoOn = false;
                }
            }
            
            canGoOn = false;
            while (!canGoOn)
            {
                try
                {

                    Console.Write("PATIENT SystolicBp:\t");
                    SystolicBp = Int32.Parse(Console.ReadLine());

                    if (SystolicBp <= 0)
                        throw new Exception("VALUE LESS THAN OR EQUAL 0");
                    canGoOn = true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("PLEASE INPUT A VALID INTEGER");
                    canGoOn = false;
                }
            }

            canGoOn = false;
            while (!canGoOn)
            {
                try
                {

                    Console.Write("PATIENT DiastolicBp:\t");
                    DiastolicBp = Int32.Parse(Console.ReadLine());
                    if (SystolicBp <= 0)
                        throw new Exception("VALUE LESS THAN OR EQUAL 0");
                    canGoOn = true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("PLEASE INPUT A VALID INTEGER");
                    canGoOn = false;
                }
            }
            if (patient == null)
                return;
            patient.CurrentVitals.SetVitals(HeartRate, Temperature, SystolicBp, DiastolicBp);
            patient.CalculateRiskScore();
            Console.WriteLine($"PATIENT {patient.Id} VITALS UPDATED");
        }
        public void DeletePatient()
        {
            Console.WriteLine("\t\tDELETE PATIENT DETAILS:");
            Console.Write("PATIENT ID:\t");
            string id = Console.ReadLine();
            Patient patient = null;
            try
            {
                patient = patients.Find(patient => patient.Id == id);
                if (patient == null)
                    throw new Exception("PATIENT DOES NOT EXIST");
                patients.Remove(patient);
                Console.WriteLine($"PATIENT ID:{patient.Id} NAME:{patient.Name} DELTED");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("TERMINATING CURRENT SEQUENCE");
                return;
            }
        }
        public void GetAllPAtients()
        {
            Console.WriteLine("|    ID    |            NAME            |  AGE  |  RISK SCORE  |");
            Console.WriteLine("--------------------------------------------------------");
            foreach(Patient patient in patients.OrderByDescending(p => p.RiskScore))
            {
                Console.WriteLine($"|{patient.Id,10}|{patient.Name, 28}|{patient.Age, 7}|{patient.RiskScore, 14}|");
            }
        }
        public void GetPateintById()
        {
            Console.WriteLine("\t\t PATIENT QUERY:");
            Console.Write("PATIENT ID:\t");
            string id = Console.ReadLine();
            Patient patient = null;
            try
            {
                patient = patients.Find(patient => patient.Id.ToUpper() == id.ToUpper());
                if (patient == null)
                    throw new Exception("PATIENT DOES NOT EXIST");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("TERMINATING CURRENT SEQUENCE");
                return;
            }
            Console.WriteLine($"ID:\t{patient.Id}\nNAME:\t{patient.Name}\nAGE:\t{patient.Age}\nRISK SCORE:\t{patient.RiskScore}");
        }
        public async Task ImportWebPatients()
        {
            List<string> webPatients = await apiService.GetNamesFromWeb();
            foreach(var name in (List<string>)webPatients)
            {
                patients.Add(new Patient(name));
            }

        }
        public void SaveData()
        {
            try
            {
                
                var options = new JsonSerializerOptions();
                options.PropertyNameCaseInsensitive = true;
                var jsonText = JsonSerializer.Serialize<List<Patient>>(patients, options);
                File.WriteAllText(filePath, jsonText);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("DATA SAVING FAILED");
            }
        }
        public void LoadData()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    var jsonText = File.ReadAllText(filePath);
                    patients = JsonSerializer.Deserialize<List<Patient>>(jsonText);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("DATA LOADING FAILED");
            }
        }
    }
}
