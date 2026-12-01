using NUnit.Framework;

namespace MiradorWorks.Settings.Tests.EditMode
{
    public sealed class LanguageNamesTests
    {
        static ChoiceOption[] Options(params string[] codes)
        {
            var options = new ChoiceOption[codes.Length];
            for (int i = 0; i < codes.Length; i++)
                options[i] = ChoiceOption.Text(codes[i], codes[i]);
            return options;
        }

        [Test]
        public void Closest_ExactCode_IsChosen()
        {
            Assert.That(LanguageNames.Closest("es-ES", Options("es", "es-ES", "en")), Is.EqualTo("es-ES"));
        }

        [Test]
        public void Closest_IgnoresCase()
        {
            Assert.That(LanguageNames.Closest("ES-es", Options("en", "es-ES")), Is.EqualTo("es-ES"));
        }

        [TestCase("es-MX", "es-ES")]
        [TestCase("es", "es-ES")]
        [TestCase("en-US", "en")]
        public void Closest_SameLanguage_IsChosenWhenThereIsNoExactMatch(string code, string expected)
        {
            Assert.That(LanguageNames.Closest(code, Options("en", "es-ES", "fr")), Is.EqualTo(expected));
        }

        [TestCase("de")]
        [TestCase("")]
        [TestCase(null)]
        public void Closest_NoMatch_ReturnsNull(string code)
        {
            Assert.That(LanguageNames.Closest(code, Options("en", "es")), Is.Null);
        }

        [Test]
        public void Label_IsTheLanguageInItselfCapitalized()
        {
            Assert.That(LanguageNames.Label("es", "fallback"), Does.StartWith("Español").IgnoreCase.And.StartWith("E"));
            Assert.That(LanguageNames.Label("en", "fallback"), Does.StartWith("English"));
        }

        [TestCase("not a culture!")]
        [TestCase("")]
        public void Label_UnknownCode_UsesTheFallback(string code)
        {
            Assert.That(LanguageNames.Label(code, "Klingon"), Is.EqualTo("Klingon"));
        }
    }
}