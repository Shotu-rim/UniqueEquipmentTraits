using System;
using Verse;

namespace UniqueEquipmentTraits.Core
{
    /// <summary>
    /// Converts game ticks into localized in-game time units.
    /// </summary>
    public static class UETTimeUtility
    {
        public const int TicksPerDay = 60000;
        public const int TicksPerHour = 2500;

        public const float TicksPerMinute =
            TicksPerHour / 60f;

        public const float TicksPerSecond =
            TicksPerMinute / 60f;

        public static string FormatTicks(int ticks)
        {
            ticks = Math.Max(0, ticks);

            if (ticks >= TicksPerDay)
            {
                return "UET_Common_GameTimeDays".Translate(
                    (ticks / (float)TicksPerDay)
                        .ToString("0.##")).ToString();
            }

            if (ticks >= TicksPerHour)
            {
                return "UET_Common_GameTimeHours".Translate(
                    (ticks / (float)TicksPerHour)
                        .ToString("0.##")).ToString();
            }

            if (ticks >= TicksPerMinute)
            {
                return "UET_Common_GameTimeMinutes".Translate(
                    (ticks / TicksPerMinute)
                        .ToString("0.##")).ToString();
            }

            return "UET_Common_GameTimeSeconds".Translate(
                (ticks / TicksPerSecond)
                    .ToString("0.##")).ToString();
        }
    }
}