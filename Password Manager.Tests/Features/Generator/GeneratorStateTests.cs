using Password_Manager.Common;
using Password_Manager.Features.Generator;

namespace Password_Manager.Tests.Features.Generator
{
    // GeneratorState es estático (compartido por todo el programa): estas pruebas no pueden
    // correr a la vez que otras que también lo usen, o se pisarían los valores.
    [DoNotParallelize]
    [TestClass]
    public class GeneratorStateTests
    {
        [TestMethod]
        public void Apply_CopiesTheSettingsIntoTheState()
        {
            GeneratorState.Apply(new AppSettings
            {
                GeneratorLength = 30,
                GeneratorUppercase = false,
                GeneratorLowercase = true,
                GeneratorNumbers = false,
                GeneratorSymbols = true
            });

            Assert.AreEqual(30, GeneratorState.Length);
            Assert.IsFalse(GeneratorState.Uppercase);
            Assert.IsTrue(GeneratorState.Lowercase);
            Assert.IsFalse(GeneratorState.Numbers);
            Assert.IsTrue(GeneratorState.Symbols);
        }

        [TestMethod]
        public void Apply_WithLengthTooShort_UsesTheMinimum()
        {
            GeneratorState.Apply(new AppSettings { GeneratorLength = 1 });

            Assert.AreEqual(GeneratorState.MinLength, GeneratorState.Length);
        }

        [TestMethod]
        public void Apply_WithLengthTooLong_UsesTheMaximum()
        {
            GeneratorState.Apply(new AppSettings { GeneratorLength = 500 });

            Assert.AreEqual(GeneratorState.MaxLength, GeneratorState.Length);
        }

        [TestMethod]
        public void Apply_WithNoTypeActive_GoesBackToTheDefaultTypes()
        {
            GeneratorState.Apply(new AppSettings
            {
                GeneratorUppercase = false,
                GeneratorLowercase = false,
                GeneratorNumbers = false,
                GeneratorSymbols = false
            });

            Assert.IsTrue(GeneratorState.Uppercase);
            Assert.IsTrue(GeneratorState.Lowercase);
            Assert.IsTrue(GeneratorState.Numbers);
            Assert.IsFalse(GeneratorState.Symbols);
        }

        [TestMethod]
        public void Apply_WithDefaultSettings_MatchesTheDefaultPreferences()
        {
            GeneratorState.Apply(new AppSettings());

            Assert.AreEqual(16, GeneratorState.Length);
            Assert.IsTrue(GeneratorState.Uppercase);
            Assert.IsTrue(GeneratorState.Lowercase);
            Assert.IsTrue(GeneratorState.Numbers);
            Assert.IsFalse(GeneratorState.Symbols);
        }
    }
}
