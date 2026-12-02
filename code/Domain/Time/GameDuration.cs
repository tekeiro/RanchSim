using System;
using static TimeConstants;

/// <summary>
/// Duración en tiempo de juego.
/// Puede ser negativa (b - a con b anterior a a).
/// </summary>
public readonly record struct GameDuration(long Minutes): IComparable<GameDuration>
{
    public static readonly GameDuration Zero = new(0);

    public double TotalHours => (double)Minutes / MINUTES_PER_HOUR;
    public double TotalDays => (double)Minutes / MINUTES_PER_DAY;

    public static GameDuration FromMinutes(long minutes) => new(minutes);
    public static GameDuration FromHours(double hours) => new((long)Math.Round(hours * MINUTES_PER_HOUR));
    public static GameDuration FromDays(double days) => new((long)Math.Round(days * MINUTES_PER_DAY));

    public int CompareTo(GameDuration other) => Minutes.CompareTo(other.Minutes);

    public static GameDuration operator +(GameDuration a, GameDuration b) => new(a.Minutes + b.Minutes);
    public static GameDuration operator -(GameDuration a, GameDuration b) => new(a.Minutes - b.Minutes);
    public static bool operator <(GameDuration a, GameDuration b) => a.Minutes < b.Minutes;
    public static bool operator >(GameDuration a, GameDuration b) => a.Minutes > b.Minutes;
    public static bool operator <=(GameDuration a, GameDuration b) => a.Minutes <= b.Minutes;
    public static bool operator >=(GameDuration a, GameDuration b) => a.Minutes >= b.Minutes;

    public override string ToString()
    {
        long abs = Math.Abs(Minutes);
        string sign = Minutes < 0 ? "-" : "";
        return $"{sign}{abs / MINUTES_PER_DAY}d {abs % MINUTES_PER_DAY / MINUTES_PER_HOUR}h {abs % MINUTES_PER_HOUR}m";
    }
}