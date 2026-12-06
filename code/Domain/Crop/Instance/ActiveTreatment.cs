

public class ActiveTreatment
{
    public TreatmentData Data { get; }
    public int DaysRemaining { get; private set; }
    public bool IsExpired => DaysRemaining <= 0;

    public ActiveTreatment(TreatmentData data)
    {
        Data = data;
        DaysRemaining = data.ProtectionDays;
    }

    public void DecrementDay()
    {
        if (!IsExpired) DaysRemaining--;
    }

}