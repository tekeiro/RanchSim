
using Godot;

[GlobalClass]
public partial class CropStage : Resource
{
    [Export]
    public Texture2D Sprite {get; set;} = null;

    [Export]
    public int GrowPointsToAdvance {get; set;} = 0;
    
}