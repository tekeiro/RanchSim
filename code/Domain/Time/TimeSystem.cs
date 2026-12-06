using System;
using static TimeConstants;

public class TimeSystem
{
    private long ticks;
    
    // segundos reales (ya escalados por la velocidad) pendientes de convertir en ticks
    private double accumulator;

    public GameSpeed Speed { get; private set; } = GameSpeed.Normal;

    /// <summary>
    /// Minutos de juego avanzados en el último Advance. Úsalo para todo lo que se mueve en la simulación.
    /// </summary>
    public double GameDeltaMinutes { get; private set; }

    /// <summary>
    /// Fracción (0–1) del minuto actual ya transcurrida. Para interpolar (luz del día, etc.).
    /// </summary>
    public float MinuteProgress => (float)(accumulator / REAL_SECONDS_PER_GAME_MINUTE);

    public GameTimestamp Now => GameTimestamp.FromTicks(ticks);

    public event Action<GameTimestamp>? MinutePassed;
    public event Action<GameTimestamp>? HourPassed;
    public event Action<GameTimestamp>? DayPassed;
    public event Action<GameTimestamp>? SeasonPassed;
    public event Action<GameTimestamp>? YearPassed;
    public event Action<GameSpeed>? SpeedChanged;


    public TimeSystem(long startTicks = 0)
    {
        ticks = startTicks;
    }

    /// <summary>
    /// Llamar una vez por frame desde Farm._Process con el delta real.
    /// </summary>
    public void Advance(double realDelta)
    {
        double before = ticks + accumulator / REAL_SECONDS_PER_GAME_MINUTE;

        accumulator += realDelta * (int)Speed;

        int ticksThisFrame = 0;
        while (accumulator >= REAL_SECONDS_PER_GAME_MINUTE && ticksThisFrame < MAX_TICKS_PER_FRAME)
        {
            accumulator -= REAL_SECONDS_PER_GAME_MINUTE;
            Tick();
            ticksThisFrame++;
        }

        // Si hemos llegado al tope, descartamos el retraso acumulado
        // en vez de arrastrarlo a los frames siguientes.
        if (accumulator >= REAL_SECONDS_PER_GAME_MINUTE)
            accumulator = 0;

        // El delta escalado sale de lo que REALMENTE ha avanzado el reloj,
        // así lo visual nunca va por delante de la simulación.
        double after = ticks + accumulator / REAL_SECONDS_PER_GAME_MINUTE;
        GameDeltaMinutes = after - before;
    }

    /// <summary>
    /// Avanza exactamente 1 minuto de juego. Público para depuración (saltar tiempo).
    /// </summary>
    public void Tick()
    {
        ticks++;
        var now = Now;

        MinutePassed?.Invoke(now);

        if (ticks % MINUTES_PER_HOUR != 0) return;
        HourPassed?.Invoke(now);

        if (ticks % MINUTES_PER_DAY != 0) return;
        DayPassed?.Invoke(now);

        if (ticks % MINUTES_PER_SEASON != 0) return;
        SeasonPassed?.Invoke(now);

        if (ticks % MINUTES_PER_YEAR != 0) return;
        YearPassed?.Invoke(now);
    }

    public void SetGameSpeed(GameSpeed newSpeed)
    {
        if (newSpeed == Speed) return;
        Speed = newSpeed;
        SpeedChanged?.Invoke(newSpeed);
    }


}