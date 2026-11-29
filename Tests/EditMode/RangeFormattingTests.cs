using System.Globalization;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MiradorWorks.Settings.Tests.EditMode
{
    public sealed class RangeFormattingTests
    {
        static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
        static readonly CultureInfo Spanish = CultureInfo.GetCultureInfo("es-ES");

        [TestCase(0.856f, 2, "0.86")]
        [TestCase(1f, 0, "1")]
        public void Number_UsesFixedDecimals(float value, int decimals, string expected)
        {
            Assert.That(RangeFormatting.Format(value, RangeValueFormat.Number, decimals, Invariant), Is.EqualTo(expected));
        }

        [Test]
        public void Number_UsesTheCultureDecimalSeparator()
        {
            Assert.That(RangeFormatting.Format(0.5f, RangeValueFormat.Number, 2, Spanish), Is.EqualTo("0,50"));
        }

        [Test]
        public void Percent_MultipliesByOneHundred()
        {
            string text = RangeFormatting.Format(0.8f, RangeValueFormat.Percent, 0, Invariant);

            Assert.That(text, Does.StartWith("80").And.EndWith("%"));
        }

        [TestCase(1.5f, 2, "×1.5")]
        [TestCase(1f, 2, "×1")]
        [TestCase(1.25f, 2, "×1.25")]
        [TestCase(1.26f, 0, "×1")]
        public void Multiplier_DropsTrailingZeros(float value, int decimals, string expected)
        {
            Assert.That(RangeFormatting.Format(value, RangeValueFormat.Multiplier, decimals, Invariant), Is.EqualTo(expected));
        }

        [Test]
        public void Decimals_OutOfRange_AreClamped()
        {
            Assert.That(RangeFormatting.Format(0.5f, RangeValueFormat.Number, -3, Invariant), Is.EqualTo("1").Or.EqualTo("0"));
            Assert.That(RangeFormatting.Format(0.5f, RangeValueFormat.Number, 99, Invariant), Is.EqualTo("0.500000"));
        }

        [Test]
        public void RangeSetting_FormatValue_UsesItsSerializedFormat()
        {
            var setting = ScriptableObject.CreateInstance<FakeRangeSetting>();
            try
            {
                var so = new SerializedObject(setting);
                so.FindProperty("valueFormat").enumValueIndex = (int)RangeValueFormat.Multiplier;
                so.FindProperty("decimals").intValue = 1;
                so.ApplyModifiedPropertiesWithoutUndo();

                Assert.That(setting.FormatValue(1.5f, Invariant), Is.EqualTo("×1.5"));
            }
            finally
            {
                Object.DestroyImmediate(setting);
            }
        }

        [Test]
        public void VolumeSetting_ShowsAPercentWithoutDecimals()
        {
            var volume = ScriptableObject.CreateInstance<VolumeSetting>();
            try
            {
                Assert.That(volume.ValueFormat, Is.EqualTo(RangeValueFormat.Percent));
                Assert.That(volume.Decimals, Is.EqualTo(0));
            }
            finally
            {
                Object.DestroyImmediate(volume);
            }
        }
    }
}