

public static class TimeConstants
{
    // Ritmo
    /// <summary>
    /// 1 min juego == 1 s real a x1
    /// </summary>
    public const double REAL_SECONDS_PER_GAME_MINUTE = 1.0;   
    
    public const int MAX_TICKS_PER_FRAME = 32;

    // Calendario (1 tick == 1 minuto de juego)
    public const int MINUTES_PER_HOUR = 60;
    public const int HOURS_PER_DAY = 24;
    public const int DAYS_PER_SEASON = 28;
    public const int SEASONS_PER_YEAR = 4;

    // Derivadas
    public const long MINUTES_PER_DAY = MINUTES_PER_HOUR * HOURS_PER_DAY;
    public const long MINUTES_PER_SEASON = MINUTES_PER_DAY * DAYS_PER_SEASON;
    public const long MINUTES_PER_YEAR = MINUTES_PER_SEASON * SEASONS_PER_YEAR;
}