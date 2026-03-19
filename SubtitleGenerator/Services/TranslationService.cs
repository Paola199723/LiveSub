using SubtitleGenerator.Models;

namespace SubtitleGenerator.Services
{
    public class TranslationService : ITranslationService
    {
        private readonly Dictionary<string, string> _mockTranslations;

        public TranslationService()
        {
            _mockTranslations = new Dictionary<string, string>
            {
                { "hola_es", "hello" },
                { "buenos días_es", "good morning" },
                { "gracias_es", "thank you" },
                { "de nada_es", "you're welcome" },
            };
        }

        public async Task<TranslationResult> TranslateAsync(string text, string targetLanguage)
        {
            return await Task.FromResult(new TranslationResult
            {
                OriginalText = text,
                TranslatedText = $"[Traducción a {targetLanguage}: {text}]",
                SourceLanguage = "auto",
                TargetLanguage = targetLanguage
            });
        }

        public async Task<List<TranslationResult>> TranslateBatchAsync(List<string> texts, string targetLanguage)
        {
            var results = new List<TranslationResult>();
            foreach (var text in texts)
            {
                var result = await TranslateAsync(text, targetLanguage);
                results.Add(result);
            }
            return results;
        }

        public List<string> GetSupportedLanguages()
        {
            return new List<string> { "español", "inglés", "francés", "alemán", "italiano", "portugués" };
        }
    }
}
