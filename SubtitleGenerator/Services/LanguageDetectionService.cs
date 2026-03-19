namespace SubtitleGenerator.Services
{
    public class LanguageDetectionService : ILanguageDetectionService
    {
        public async Task<string> DetectLanguageAsync(string text)
        {
            var (language, _) = await DetectLanguageWithConfidenceAsync(text);
            return language;
        }

        public async Task<(string Language, float Confidence)> DetectLanguageWithConfidenceAsync(string text)
        {
            // Simulación básica de detección de idioma
            // En producción, isto usaría un modelo ML local o Whisper
            return await Task.FromResult(DetectLanguageSimple(text));
        }

        private (string Language, float Confidence) DetectLanguageSimple(string text)
        {
            // Palabras comunes en español
            var spanishWords = new[] { "el", "la", "de", "que", "y", "a", "en", "es", "se", "los", "le", "un", "por", "con", "para", "una", "están", "está" };
            
            // Palabras comunes en inglés
            var englishWords = new[] { "the", "and", "is", "to", "of", "a", "in", "that", "it", "you", "for", "on", "are", "with", "was" };

            var words = text.ToLower().Split(new[] { ' ', ',', '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            
            int spanishCount = words.Count(w => spanishWords.Contains(w));
            int englishCount = words.Count(w => englishWords.Contains(w));

            if (spanishCount > englishCount)
                return ("es", 0.8f);
            else if (englishCount > spanishCount)
                return ("en", 0.8f);
            else
                return ("unknown", 0.5f);
        }
    }
}
