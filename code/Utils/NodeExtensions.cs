using Godot;

public static class NodeExtensions
{
    public static void RemoveAllChildren(this Node node)
    {
        foreach(var child in node.GetChildren())
        {
            child.QueueFree();
        }
    }
}