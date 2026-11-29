using System;
using System.Globalization;
using UnityEngine;

namespace MiradorWorks.Settings
{
    public abstract class RangeSetting : SettingDefinition<float>
    {
        [SerializeField] float min;
        [SerializeField] float max;
        [Tooltip("0 = continuous")]
        [SerializeField] float step;
        [SerializeField] float defaultValue = 1f;

        [Header("Display")]
        [Tooltip("How the value is shown in the UI. It does not change what is saved.")]
        [SerializeField] RangeValueFormat valueFormat = RangeValueFormat.Number;
        [Range(0, RangeFormatting.MaxDecimals)]
        [SerializeField] int decimals = 2;

        protected RangeSetting() { }

        /// <summary>
        /// Lets a subclass set its own range and default. Values saved in the asset still win:
        /// Unity deserializes them after the constructor runs.
        /// </summary>
        protected RangeSetting(float min, float max, float step, float defaultValue)
        {
            this.min = min;
            this.max = max;
            this.step = step;
            this.defaultValue = defaultValue;
        }

        protected RangeSetting(float min, float max, float step, float defaultValue, RangeValueFormat valueFormat, int decimals)
            : this(min, max, step, defaultValue)
        {
            this.valueFormat = valueFormat;
            this.decimals = decimals;
        }

        public float Min => min;
        public float Max => max;
        public float Step => step;
        public RangeValueFormat ValueFormat => valueFormat;
        public int Decimals => decimals;

        /// <summary>
        /// Text for the UI, e.g. "85 %". <paramref name="provider"/> is the culture to format with
        /// (the current culture if null). Override it for other units, e.g. "90º".
        /// </summary>
        public virtual string FormatValue(float value, IFormatProvider provider = null) =>
            RangeFormatting.Format(value, valueFormat, decimals, provider ?? CultureInfo.CurrentCulture);

        public override float GetDefault(SettingsContext context) => defaultValue;

        public override float Sanitize(float value, SettingsContext context)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
                value = GetDefault(context);

            value = Mathf.Clamp(value, min, max);

            if (step > 0f)
            {
                value = min + Mathf.Round((value - min) / step) * step;
                value = Mathf.Min(value, max);
            }

            return value;
        }

        // Invariant culture: with es-ES, 1.5 would be written as "1,5" and break the file on another machine.
        public override string Serialize(float value) => value.ToString("R", CultureInfo.InvariantCulture);

        public override bool TryDeserialize(string raw, out float value)
        {
            if (float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                && !float.IsNaN(value) && !float.IsInfinity(value))
                return true;

            value = default;
            return false;
        }

        public override bool AreEqual(float a, float b) => Mathf.Approximately(a, b);

        protected virtual void OnValidate()
        {
            if (max < min) max = min;
            if (step < 0f) step = 0f;
            defaultValue = Mathf.Clamp(defaultValue, min, max);
            decimals = Mathf.Clamp(decimals, 0, RangeFormatting.MaxDecimals);
        }
    }
}