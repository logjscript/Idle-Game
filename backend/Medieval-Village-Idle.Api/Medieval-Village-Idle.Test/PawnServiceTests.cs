using Medieval_Village_Idle.Api.Models;
using Medieval_Village_Idle.Api.Models.Enums;
using Medieval_Village_Idle.Api.Services;

namespace Medieval_Village_Idle.Test;

public class PawnServiceTests
{
    [Theory]
    [InlineData(0, 0, 1, 0, 1, true)]
    [InlineData(0, 0, 1, 1, 1, false)]
    [InlineData(0, 0, 2, 0, 1, false)]
    [InlineData(0, 0, 0, 0, 1, true)]

    public void CanPawnMoveToLocation_WithRandomValues_ReturnsCorrectBool(int startX, int startY, int targetX, int targetY, int validMoveDistance, bool expectedBool)
    {
        var pawn = new Pawn(1, "Logan", Gender.Male, PawnClass.Miner, new Location(startX, startY));
        var targetLocation = new Location(targetX, targetY);
        var pawnService = new PawnService();
        
        var actualBool = pawnService.CanPawnMoveToLocation(pawn, targetLocation, validMoveDistance);
        
        Assert.Equal(expectedBool, actualBool);
    }
    
    [Theory]
    [InlineData(0, 0, 0, 1, 0, 1)]
    [InlineData(0, 0, 1, 0, 1, 0)]
    [InlineData(0, 0, 0, 0, 0, 0)]

    public void MovePawn_WithValidValues_ReturnsPawn(int startX, int startY, int targetX, int targetY, int expectedX, int expectedY)
    {
        var pawn = new Pawn(1, "Logan", Gender.Male, PawnClass.Miner, new Location(startX, startY));
        var pawnService = new PawnService();
        var expectedLocation = new Location(expectedX, expectedY);
        
        var actualLocation = pawnService.MovePawn(pawn, new Location(targetX, targetY)).Location;
        
        Assert.Equal(expectedLocation, actualLocation);
    }
}