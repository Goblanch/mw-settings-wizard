namespace MiradorWorks.Settings
{
    /// <summary>
    /// How a RangeSetting value is shown in the UI. It never changes what is saved.
    /// </summary>
    public enum RangeValueFormat
    {
        /// <summary>0.85/// </summary>
        Number,
        /// <summary>85% (the value times 100)/// </summary>
        Percent,
        /// <summary>x1.5/// </summary>
        Multiplier
    }
}