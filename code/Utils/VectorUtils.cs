using System.Collections;
using System.Collections.Generic;
using Godot;

public static class VectorUtils
{

    /// <summary>
    /// Orientation of an direction
    /// </summary>
    /// <param name="dir">Direction vector (normally its target - origin)</param>
    /// <returns>Orientation</returns>
    public static Orientation DirectionToOrientation(Vector2 dir)
    {
        // Eje dominante: también vale para las diagonales
        if (Mathf.Abs(dir.X) > Mathf.Abs(dir.Y))
            return dir.X > 0 ? Orientation.Right : Orientation.Left;
        return dir.Y > 0 ? Orientation.Down : Orientation.Up;
    }

    /// <summary>
    /// Orientation of entity in origin that wants to look after target. 
    /// </summary>
    /// <param name="origin">Origin position</param>
    /// <param name="target">Position where it wants to face towards</param>
    /// <returns>Orientation to look to target or null if its already in target</returns>
    public static Orientation? FaceTowards(Vector2 origin, Vector2 target)
    {
        var dir = target - origin;
        // está encima: se queda como estaba
        if (dir.LengthSquared() < 0.0001f)
            return null;
        return DirectionToOrientation(dir);
    }

    /// <summary>
    /// Calculates length for a path given by a sequence of points from a start point.
    /// </summary>
    /// <param name="start">Start point</param>
    /// <param name="path">Path expressed like a sequence of points interconnected</param>
    /// <returns>float number with path length</returns>
    public static float PathLength(Vector2 start, IEnumerable<Vector2> path)
    {
        float total = 0f;
        var prev = start;
        foreach(var point in path)
        {
            total += prev.DistanceTo(point);
            prev = point;
        }
        return total;
    }

}