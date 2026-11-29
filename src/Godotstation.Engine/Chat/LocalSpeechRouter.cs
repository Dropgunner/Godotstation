using System;
using System.Collections.Generic;
using System.Numerics;

namespace Godotstation.Engine.Chat;

/// <param name="IgnoresWalls">True for the dead, who hear anything in range whatever stands between.</param>
public sealed record LocalChatListener(int PeerId, Vector2 Position, float HearingRange = 14f, bool IgnoresWalls = false);

/// <summary>Server-side listener selection for Unitystation-style local speech.</summary>
public static class LocalSpeechRouter
{
    public const float DefaultHearingRange = 14f;

    public static IReadOnlyList<int> FindListeners(
        int speakerPeerId,
        Vector2 speechPosition,
        IEnumerable<LocalChatListener> listeners,
        Func<Vector2, Vector2, bool> hasLineOfSight)
    {
        if (speakerPeerId <= 0) throw new ArgumentOutOfRangeException(nameof(speakerPeerId));
        if (!IsFinite(speechPosition)) throw new ArgumentOutOfRangeException(nameof(speechPosition));
        ArgumentNullException.ThrowIfNull(listeners);
        ArgumentNullException.ThrowIfNull(hasLineOfSight);

        var recipients = new List<int>();
        var seenPeers = new HashSet<int>();
        foreach (LocalChatListener listener in listeners)
        {
            if (listener.PeerId <= 0 || !IsFinite(listener.Position) ||
                !float.IsFinite(listener.HearingRange) || listener.HearingRange < 0 ||
                !seenPeers.Add(listener.PeerId))
                continue;

            if (listener.PeerId == speakerPeerId ||
                (Vector2.DistanceSquared(speechPosition, listener.Position) <= listener.HearingRange * listener.HearingRange &&
                 (listener.IgnoresWalls || hasLineOfSight(speechPosition, listener.Position))))
                recipients.Add(listener.PeerId);
        }

        return recipients.AsReadOnly();
    }

    private static bool IsFinite(Vector2 position) => float.IsFinite(position.X) && float.IsFinite(position.Y);
}

/// <summary>Grid line cast that ignores the speaker and listener's occupied endpoint tiles.</summary>
public static class GridLineOfSight
{
    public static bool IsClear(Vector2 from, Vector2 to, Func<int, int, bool> isBlocked)
    {
        ArgumentNullException.ThrowIfNull(isBlocked);
        if (!float.IsFinite(from.X) || !float.IsFinite(from.Y) ||
            !float.IsFinite(to.X) || !float.IsFinite(to.Y))
            return false;

        int x = (int)MathF.Round(from.X);
        int y = (int)MathF.Round(from.Y);
        int endX = (int)MathF.Round(to.X);
        int endY = (int)MathF.Round(to.Y);
        long dx = Math.Abs((long)endX - x);
        long dy = Math.Abs((long)endY - y);
        int stepX = x < endX ? 1 : -1;
        int stepY = y < endY ? 1 : -1;
        long crossedX = 0;
        long crossedY = 0;

        while (x != endX || y != endY)
        {
            if (x == endX)
            {
                y += stepY;
                crossedY++;
                if ((x != endX || y != endY) && isBlocked(x, y)) return false;
            }
            else if (y == endY)
            {
                x += stepX;
                crossedX++;
                if ((x != endX || y != endY) && isBlocked(x, y)) return false;
            }
            else
            {
                // Compare the next vertical and horizontal grid-boundary crossing times.
                // Equality means the center-to-center segment passes through a grid corner.
                decimal xCrossing = (2m * crossedX + 1) * dy;
                decimal yCrossing = (2m * crossedY + 1) * dx;
                int crossingOrder = xCrossing.CompareTo(yCrossing);

                if (crossingOrder == 0)
                {
                    bool xSideBlocked = isBlocked(x + stepX, y);
                    bool ySideBlocked = isBlocked(x, y + stepY);
                    if (xSideBlocked && ySideBlocked) return false;

                    x += stepX;
                    y += stepY;
                    crossedX++;
                    crossedY++;
                }
                else if (crossingOrder < 0)
                {
                    x += stepX;
                    crossedX++;
                }
                else
                {
                    y += stepY;
                    crossedY++;
                }

                if ((x != endX || y != endY) && isBlocked(x, y)) return false;
            }
        }

        return true;
    }
}
