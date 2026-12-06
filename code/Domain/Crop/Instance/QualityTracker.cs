using Godot;

public class QualityTracker
{
    private int sum = 0;
    private int hours = 0;
    private int penalty = 0;


    public int GetQualityPoints()
    {
        // Sin mediciones todavía (recién plantada) → calidad media
        if (hours == 0) return GameConstants.STAT_MAX / 2;
        return Mathf.Clamp((int)(sum / hours) - penalty, 0, GameConstants.STAT_MAX);
    }

    public Quality GetQuality() => FromPoints(GetQualityPoints());

    public static Quality FromPoints(int points)
    {
        if (points < 200) return Quality.Poor;
        if (points < 400) return Quality.Bad;
        if (points < 600) return Quality.Normal;
        if (points < 800) return Quality.Good;
        return Quality.Excellent;
    }

    public void Score(int care)
    {
        sum += care;
        hours++;
    }

    public void AddPenalty(int points)
    {
        if (points > 0) penalty += points;
    }

}