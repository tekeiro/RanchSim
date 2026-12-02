using System;
using static TimeConstants;


/// <summary>
/// Vista legible de un instante del juego. La fuente de verdad son los ticks.
/// Year y Day empiezan en 1; Hour (0–23) y Minute (0–59) en 0.
/// </summary>
public readonly record struct GameTimestamp(int Year, Season Season, int Day, int Hour, int Minute)
    : IComparable<GameTimestamp>
{
    public static GameTimestamp FromTicks(long ticks)
    {
        if (ticks < 0)
            throw new ArgumentOutOfRangeException(nameof(ticks), "Los ticks no pueden ser negativos");

        long year = ticks / MINUTES_PER_YEAR;
        long rest = ticks % MINUTES_PER_YEAR;

        int season = (int)(rest / MINUTES_PER_SEASON);
        rest %= MINUTES_PER_SEASON;

        int day = (int)(rest / MINUTES_PER_DAY);
        rest %= MINUTES_PER_DAY;

        int hour = (int)(rest / MINUTES_PER_HOUR);
        int minute = (int)(rest % MINUTES_PER_HOUR);

        return new GameTimestamp((int)year + 1, (Season)season, day + 1, hour, minute);
    }

    public long ToTicks() =>
          (Year - 1) * MINUTES_PER_YEAR
        + (int)Season * MINUTES_PER_SEASON
        + (Day - 1) * MINUTES_PER_DAY
        + Hour * MINUTES_PER_HOUR
        + Minute;

    // Tiempo transcurrido: now - plantedAt
    public static GameDuration operator -(GameTimestamp a, GameTimestamp b)
        => new(a.ToTicks() - b.ToTicks());

    // Instante futuro: plantedAt + crop.GrowthTime
    public static GameTimestamp operator +(GameTimestamp t, GameDuration d)
        => FromTicks(t.ToTicks() + d.Minutes);

    public int CompareTo(GameTimestamp other) => ToTicks().CompareTo(other.ToTicks());
    public static bool operator <(GameTimestamp a, GameTimestamp b) => a.CompareTo(b) < 0;
    public static bool operator >(GameTimestamp a, GameTimestamp b) => a.CompareTo(b) > 0;
    public static bool operator <=(GameTimestamp a, GameTimestamp b) => a.CompareTo(b) <= 0;
    public static bool operator >=(GameTimestamp a, GameTimestamp b) => a.CompareTo(b) >= 0;


    public override string ToString() => $"Año {Year}, {Season} {Day}, {Hour:00}:{Minute:00}";

}