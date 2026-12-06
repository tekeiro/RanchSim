

public static class IntMath
{
    /// Aplica un porcentaje (p. ej. 20 = +20%, -10 = -10%) redondeando al más cercano.
    public static int ApplyPercent(int value, int percent)
    {
        long scaled = (long)value * (100 + percent);   // long para evitar overflow
        return (int)((scaled + 50) / 100);
    }

    /// <summary>value × permil / 1000. Ej: PerMil(50, 500) = 25.</summary>
    public static int PerMil(int value, int permil) => (int)((long)value * permil / 1000);

}