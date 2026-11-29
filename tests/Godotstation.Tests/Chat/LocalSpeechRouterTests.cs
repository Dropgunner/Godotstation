using System.Collections.Generic;
using System.Numerics;
using Godotstation.Engine.Chat;
using Xunit;

namespace Godotstation.Tests.Chat;

public sealed class LocalSpeechRouterTests
{
    [Fact]
    public void LocalSpeechUsesListenerRangeAndIncludesSpeaker()
    {
        var listeners = new[]
        {
            new LocalChatListener(1, Vector2.Zero),
            new LocalChatListener(2, new Vector2(14, 0)),
            new LocalChatListener(3, new Vector2(14.01f, 0)),
            new LocalChatListener(4, new Vector2(2, 0), HearingRange: 1),
        };

        IReadOnlyList<int> recipients = LocalSpeechRouter.FindListeners(1, Vector2.Zero, listeners, (_, _) => true);

        Assert.Equal(new[] { 1, 2 }, recipients);
    }

    [Fact]
    public void WallsOccludeSpeechButSpeakerAlwaysReceivesTheirOwnMessage()
    {
        var listeners = new[]
        {
            new LocalChatListener(1, new Vector2(-2, 0)),
            new LocalChatListener(2, new Vector2(2, 0)),
        };
        var walls = new HashSet<(int X, int Y)> { (0, 0) };

        IReadOnlyList<int> recipients = LocalSpeechRouter.FindListeners(
            1, new Vector2(-2, 0), listeners,
            (from, to) => GridLineOfSight.IsClear(from, to, (x, y) => walls.Contains((x, y))));

        Assert.Equal(new[] { 1 }, recipients);
    }

    [Fact]
    public void OpenDoorwayPreservesLineOfSightAndInvalidListenersAreSkipped()
    {
        var listeners = new[]
        {
            new LocalChatListener(1, new Vector2(-2, 0)),
            new LocalChatListener(2, new Vector2(2, 0)),
            new LocalChatListener(0, Vector2.Zero),
            new LocalChatListener(2, Vector2.One),
        };
        var walls = new HashSet<(int X, int Y)> { (0, -1), (0, 1) };

        IReadOnlyList<int> recipients = LocalSpeechRouter.FindListeners(
            1, new Vector2(-2, 0), listeners,
            (from, to) => GridLineOfSight.IsClear(from, to, (x, y) => walls.Contains((x, y))));

        Assert.Equal(new[] { 1, 2 }, recipients);
    }

    [Theory]
    [InlineData(0, 0, 1, 1)]
    [InlineData(1, 1, 0, 0)]
    [InlineData(0, 0, 3, 3)]
    [InlineData(3, 3, 0, 0)]
    public void SealedDiagonalCornerBlocksLineInEitherDirection(int fromX, int fromY, int toX, int toY)
    {
        var walls = new HashSet<(int X, int Y)> { (1, 0), (0, 1) };

        bool clear = GridLineOfSight.IsClear(new Vector2(fromX, fromY), new Vector2(toX, toY),
            (x, y) => walls.Contains((x, y)));

        Assert.False(clear);
    }

    [Fact]
    public void SealedCornerBlocksLivingListenersButNotGhosts()
    {
        var listeners = new[]
        {
            new LocalChatListener(1, Vector2.Zero),
            new LocalChatListener(2, Vector2.One),
            new LocalChatListener(3, Vector2.One, IgnoresWalls: true),
        };
        var walls = new HashSet<(int X, int Y)> { (1, 0), (0, 1) };

        IReadOnlyList<int> recipients = LocalSpeechRouter.FindListeners(1, Vector2.Zero, listeners,
            (from, to) => GridLineOfSight.IsClear(from, to, (x, y) => walls.Contains((x, y))));

        Assert.Equal(new[] { 1, 3 }, recipients);
    }

    [Theory]
    [InlineData(0, 0, 1, 1)]
    [InlineData(1, 1, 0, 0)]
    [InlineData(0, 0, 3, 3)]
    [InlineData(3, 3, 0, 0)]
    public void DiagonalCornerWithOneOpenSidePreservesLineOfSight(int fromX, int fromY, int toX, int toY)
    {
        var walls = new HashSet<(int X, int Y)> { (1, 0) };

        bool clear = GridLineOfSight.IsClear(new Vector2(fromX, fromY), new Vector2(toX, toY),
            (x, y) => walls.Contains((x, y)));

        Assert.True(clear);
    }

    [Fact]
    public void LineOfSightContinuesToIgnoreBlockedEndpointTiles()
    {
        var walls = new HashSet<(int X, int Y)> { (0, 0), (2, 0) };

        bool clearForward = GridLineOfSight.IsClear(Vector2.Zero, new Vector2(2, 0),
            (x, y) => walls.Contains((x, y)));
        bool clearBackward = GridLineOfSight.IsClear(new Vector2(2, 0), Vector2.Zero,
            (x, y) => walls.Contains((x, y)));

        Assert.True(clearForward);
        Assert.True(clearBackward);
    }

    [Fact]
    public void NonCornerDiagonalStepChecksTheCellTheLineActuallyCrosses()
    {
        var offPathWall = new HashSet<(int X, int Y)> { (0, 1) };
        var onPathWall = new HashSet<(int X, int Y)> { (1, 0) };

        bool clearPastOffPathWall = GridLineOfSight.IsClear(Vector2.Zero, new Vector2(3, 2),
            (x, y) => offPathWall.Contains((x, y)));
        bool clearPastOnPathWall = GridLineOfSight.IsClear(Vector2.Zero, new Vector2(3, 2),
            (x, y) => onPathWall.Contains((x, y)));

        Assert.True(clearPastOffPathWall);
        Assert.False(clearPastOnPathWall);
    }
}
