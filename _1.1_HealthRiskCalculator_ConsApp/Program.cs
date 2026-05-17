namespace _1._1_HealthRiskCalculator_ConsApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.Title = "Health Risk Calculator";
            AppManager appManager = new AppManager();
            int choice = 1;
            //Console.WriteLine(appManager.title);
            //Console.WriteLine(appManager.command);
            while (choice > 0)
            {
                
                bool canContinue = true;
                Console.WriteLine("\n\n");
                Console.WriteLine(appManager.title);
                Console.WriteLine(appManager.command);
                while (canContinue)
                {
                    try
                    {
                        choice = Int32.Parse(Console.ReadLine());
                        if (choice < 0)
                            throw new Exception("CHOICE LESS THAN 0");
                        canContinue = false;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine("PLEASE INPUT A VALID NUMBER 0 OR ABOVE");
                    }
                }
                switch(choice)
                {
                    case 1:
                        Console.Clear();
                        appManager.AddPatient();
                        break;
                    case 2:
                        Console.Clear();
                        appManager.RecordVitals();
                        break;  
                    case 3:
                        Console.Clear();
                        appManager.DeletePatient();
                        break;
                    case 4:
                        Console.Clear();
                        appManager.GetAllPAtients();
                        break;
                    case 5:
                        Console.Clear();
                        appManager.GetPateintById();
                        break;
                    case 6:
                        Console.Clear();
                        await appManager.ImportWebPatients();
                        break;
                    default:
                        break;
                }
                appManager.SaveData();
            }

        }
    }
}
