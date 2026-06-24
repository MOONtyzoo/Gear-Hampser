using UnityEngine;

public static class GridSnapUtility
{
    /// <summary>
    /// Snaps a Vector3 to the nearest 0.5 units.
    /// </summary>
    public static Vector2 SnapVector(Vector2 position, float snapInterval)
    {
        return new Vector2(
            SnapValue(position.x, snapInterval),
            SnapValue(position.y, snapInterval)
        );
    }
    
    /// <summary>
    /// Snaps a Vector3 to the nearest 0.5 units.
    /// </summary>
    public static Vector3 SnapVector(Vector3 position, float snapInterval)
    {
        return new Vector3(
            SnapValue(position.x, snapInterval),
            SnapValue(position.y, snapInterval),
            SnapValue(position.z, snapInterval)
        );
    }

    /// <summary>
    /// Rounds a float to the nearest multiple of 'snapInterval'.
    /// </summary>
    private static float SnapValue(float value, float snapInterval)
    {
        if (snapInterval <= 0f)
            return value; // Avoid division by zero or negative intervals

        return Mathf.Round(value / snapInterval) * snapInterval;
    }
}