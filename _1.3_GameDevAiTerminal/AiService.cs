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
            // 1. Grab the hidden key from Windows
            string apiKey = Environment.GetEnvironmentVariable("GOOGLE_API_KEY");

            if (string.IsNullOrEmpty(apiKey))
            {
                throw new Exception("CRITICAL ERROR: API Key missing from Environment Variables.");
            }

            // 2. Initialize the AI with the key and tell it which model to use
            var googleAI = new Client();
            _model = googleAI;
        }

        public async Task<string> GenerateSciFiLore(string prompt)
        {
            try
            {
                // We add a little system instruction to set the context for "The Codec"
                string fullPrompt = $"You are an AI terminal in a 2D sci-fi pixel art world. " +
                                    $"Respond to the following prompt in a gritty, cyber-punk tone:\n\n" +
                                    $"{prompt}";

                // 3. Send the prompt to the AI and wait for the response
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
