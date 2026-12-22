using Password_Manager.Services;

namespace Password_Manager.Tests.Services
{
    [TestClass]
    public class ColorMathTests
    {
        [TestMethod]
        public void FromHex_ReadsEachChannel()
        {
            Rgb color = Rgb.FromHex("#047857");

            Assert.AreEqual(new Rgb(4, 120, 87), color);
        }

        [TestMethod]
        public void FromHex_WorksWithoutTheHash()
        {
            Assert.AreEqual(new Rgb(4, 120, 87), Rgb.FromHex("047857"));
        }

        [TestMethod]
        public void FromHex_WithWrongLength_Throws()
        {
            Assert.ThrowsExactly<FormatException>(() => Rgb.FromHex("#12"));
        }

        [TestMethod]
        public void ToHex_WritesUppercaseWithHash()
        {
            Assert.AreEqual("#047857", new Rgb(4, 120, 87).ToHex());
        }

        [TestMethod]
        public void Mix_WithZero_KeepsTheFirstColor()
        {
            Rgb first = Rgb.FromHex("#047857");

            Assert.AreEqual(first, ColorMath.Mix(first, Rgb.FromHex("#FFFFFF"), 0));
        }

        [TestMethod]
        public void Mix_WithOne_ReturnsTheSecondColor()
        {
            Rgb second = Rgb.FromHex("#005FB8");

            Assert.AreEqual(second, ColorMath.Mix(Rgb.FromHex("#047857"), second, 1));
        }

        [TestMethod]
        public void Mix_WithHalf_ReturnsTheMiddle()
        {
            Rgb middle = ColorMath.Mix(Rgb.FromHex("#000000"), Rgb.FromHex("#FFFFFF"), 0.5);

            Assert.AreEqual(new Rgb(128, 128, 128), middle);
        }

        [TestMethod]
        public void Mix_ClampsTheAmount()
        {
            Rgb second = Rgb.FromHex("#005FB8");

            Assert.AreEqual(second, ColorMath.Mix(Rgb.FromHex("#047857"), second, 2));
        }

        [TestMethod]
        public void Lighten_WithOne_IsWhite()
        {
            Assert.AreEqual(Rgb.FromHex("#FFFFFF"), ColorMath.Lighten(Rgb.FromHex("#047857"), 1));
        }

        [TestMethod]
        public void Darken_WithOne_IsBlack()
        {
            Assert.AreEqual(Rgb.FromHex("#000000"), ColorMath.Darken(Rgb.FromHex("#047857"), 1));
        }

        [TestMethod]
        public void Contrast_BlackOnWhite_Is21()
        {
            double contrast = ColorMath.Contrast(Rgb.FromHex("#000000"), Rgb.FromHex("#FFFFFF"));

            Assert.AreEqual(21.0, contrast, 0.01);
        }

        [TestMethod]
        public void Contrast_SameColor_Is1()
        {
            Rgb color = Rgb.FromHex("#047857");

            Assert.AreEqual(1.0, ColorMath.Contrast(color, color), 0.001);
        }

        [TestMethod]
        public void Contrast_IsTheSameInBothDirections()
        {
            Rgb a = Rgb.FromHex("#047857");
            Rgb b = Rgb.FromHex("#F9FAFA");

            Assert.AreEqual(ColorMath.Contrast(a, b), ColorMath.Contrast(b, a), 0.0001);
        }

        [TestMethod]
        public void Contrast_OfTheProposedButtonColors_PassesTheMinimum()
        {
            // Las letras #F9FAFA sobre el verde y el azul que propuse deben leerse bien (mínimo 4,5).
            Rgb text = Rgb.FromHex("#F9FAFA");

            Assert.IsTrue(ColorMath.Contrast(Rgb.FromHex("#047857"), text) >= 4.5, "verde");
            Assert.IsTrue(ColorMath.Contrast(Rgb.FromHex("#005FB8"), text) >= 4.5, "azul");
        }

        [TestMethod]
        public void ReadableTextOn_DarkBackground_ChoosesTheLightText()
        {
            Rgb light = Rgb.FromHex("#F9FAFA");
            Rgb dark = Rgb.FromHex("#000000");

            Assert.AreEqual(light, ColorMath.ReadableTextOn(Rgb.FromHex("#047857"), light, dark));
        }

        [TestMethod]
        public void ReadableTextOn_LightBackground_ChoosesTheDarkText()
        {
            Rgb light = Rgb.FromHex("#F9FAFA");
            Rgb dark = Rgb.FromHex("#000000");

            Assert.AreEqual(dark, ColorMath.ReadableTextOn(Rgb.FromHex("#FFC107"), light, dark));
        }

        [TestMethod]
        public void Shift_OnADarkColor_MakesItLighter()
        {
            Rgb dark = Rgb.FromHex("#047857");

            Assert.IsTrue(ColorMath.Luminance(ColorMath.Shift(dark, 0.1)) > ColorMath.Luminance(dark));
        }

        [TestMethod]
        public void Shift_OnALightColor_MakesItDarker()
        {
            Rgb light = Rgb.FromHex("#F9FAFA");

            Assert.IsTrue(ColorMath.Luminance(ColorMath.Shift(light, 0.1)) < ColorMath.Luminance(light));
        }
    }
}
