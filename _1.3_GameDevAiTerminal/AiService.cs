using System;
using System.Collections.Generic;
using System.Text;
using Google.GenAI;

namespace _1._3_GameDevAiTerminal
{
    internal class AiService
    {
        private readonly Client _model;

        public AiService()
        {
            string apiKey = Environment.GetEnvironmentVariable("GOOGLE_API_KEY");

            if (string.IsNullOrEmpty(apiKey))
            {
                throw new Exception("CRITICAL ERROR: API Key missing from Environment Variables.");
            }

            var googleAI = new Client();
            _model = googleAI;
        }

        public async Task<string> GenerateSciFiLore(string prompt)
        {
            try
            {
                string fullPrompt = $"You are an AI terminal in a 2D sci-fi pixel art world. " +
                                    $"Respond to the following prompt in a gritty, cyber-punk tone:\n\n" +
                                    $"{prompt}";

                var response = await _model.Models.GenerateContentAsync("gemini-2.5-flash", fullPrompt);

                return response.Candidates[0].Content.Parts[0].Text;
            }
            catch (Exception ex)
            {
                string errorMessage = $"SYSTEM FAILURE: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nINNER CAUSE: {ex.InnerException.Message}";
                }
                return errorMessage;
            }
        }
    }
}
