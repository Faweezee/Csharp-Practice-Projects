namespace _1._3_GameDevAiTerminal
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.Title = "AI Terminal";
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("INITIALIZING SECURE CONNECTION...");

            AiService aiService;
            try
            {
                aiService = new AiService();
                Console.WriteLine("CONNECTION ESTABLISHED. WAITING FOR INPUT.\n");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                return; 
            }

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("\nUSER > ");
                string input = Console.ReadLine();

                if (input.ToLower() == "exit")
                {
                    break;
                }

                if (string.IsNullOrWhiteSpace(input))
                {
                    continue;
                }

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("PROCESSING...");

                string response = await aiService.GenerateSciFiLore(input);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nAI > {response}\n");
            }
        }
    }
}
