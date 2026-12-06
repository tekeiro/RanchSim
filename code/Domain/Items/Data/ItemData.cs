using Godot;

public abstract partial class ItemData : GameData
{

    [Export]
    public Texture2D Icon {get; set;} = null;

    [Export]
    public int BuyPrice {get; set;} = 0;


    [Export]
    public int SellPrice {get; set;} = 0;


    public int SellPriceByQuality(Quality quality)
    {
        switch(quality)
        {
            case Quality.Poor: return IntMath.ApplyPercent(SellPrice, -60);
            case Quality.Bad: return IntMath.ApplyPercent(SellPrice, -20);
            case Quality.Normal: return SellPrice;
            case Quality.Good: return IntMath.ApplyPercent(SellPrice, 20);
            case Quality.Excellent: return IntMath.ApplyPercent(SellPrice, 50);
            default: return SellPrice;
        }
    }

}