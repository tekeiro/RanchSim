using Godot;

public static class GameConstants
{
    public static int INITIAL_MONEY = 40_000;
    public static int NUMBER_OF_CANDIDATES = 10;

    public const int STAT_MAX = 1000;

    public static readonly Color ValidColor   = new(0.4f, 1f, 0.4f, 0.6f);
    public static readonly Color InvalidColor = new(1f, 0.3f, 0.3f, 0.6f);

    // ===================== TRABAJADORES =====================
    /// <summary>Velocidad al caminar, en celdas por minuto de juego.</summary>
    public const float WORKER_WALK_CELLS_PER_MINUTE = 2f;

    // ===================== CULTIVOS =====================
    /// <summary>Puntos de Care que se pierden por cada punto fuera del rango óptimo.</summary>
    public const int CARE_PENALTY_PER_POINT_OUT_OF_RANGE = 3;

    /// <summary>Humedad que pierde por hora un suelo sin planta viva.</summary>
    public const int SOIL_EVAPORATION_PER_HOUR = 2;

    /// <summary>Salud que recupera una planta por hora si su Care llega al mínimo.</summary>
    public const int HEALTH_REGEN_PER_HOUR = 2;
    public const int HEALTH_REGEN_MIN_CARE = 700;

    /// <summary>Daño máximo por hora por sequía (cuando el factor de agua llega a 0).</summary>
    public const int DROUGHT_DAMAGE_PER_HOUR = 10;

    /// <summary>Daño máximo por hora por exceso de nutrientes (quemado).</summary>
    public const int NUTRIENT_BURN_DAMAGE_PER_HOUR = 5;

    /// <summary>Variación aleatoria de la cosecha, en % del rango de BaseYield.</summary>
    public const int YIELD_SPREAD_PERCENT = 15;

    /// <summary>% extra de probabilidad de hongos si la parcela está encharcada.</summary>
    public const int OVERWATER_FUNGUS_BONUS_PERCENT = 100;

    /// <summary>% extra de probabilidad de malas hierbas si hay exceso de nutrientes.</summary>
    public const int OVERNUTRIENT_WEED_BONUS_PERCENT = 100;

}