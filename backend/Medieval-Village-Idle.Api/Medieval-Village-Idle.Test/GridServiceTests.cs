using Medieval_Village_Idle.Api.Models;
using Medieval_Village_Idle.Api.Services;

namespace Medieval_Village_Idle.Test;

public class GridServiceTests
{
    [Theory]
    [InlineData(5, 5, 1, 0, true)]
    [InlineData(5, 5, 0, 1, true)]
    [InlineData(5, 5, 4, 4, true)]
    [InlineData(5, 5, 5, 5, false)]
    [InlineData(5, 5, 0, -1, false)]
    [InlineData(5, 5, -1, 0, false)]
    [InlineData(5, 5, 6, 6, false)]
    [InlineData(5, 5, -1, -2, false)]

    public void LocationIsValid_WithRandomValues_ReturnsCorrectBool(int arrayX, int arrayY, int locationX, int locationY, bool expectedBool)
    {
        var gridService = new GridService(arrayX, arrayY);
        var locationToValidate = new Location(locationX, locationY);
        
        var actualBool = gridService.LocationIsValid(locationToValidate);
        
        Assert.Equal(expectedBool, actualBool);
    }
    
    [Theory]
    [InlineData(5, 5, 5, 5)]
    [InlineData(5, 5, 0, -1)]
    [InlineData(5, 5, -1, 0)]
    [InlineData(5, 5, 6, 6)]
    [InlineData(5, 5, -1, -2)]

    public void GetTile_WithInvalidPosition_ReturnsNull(int arrayX, int arrayY, int locationX, int locationY)
    {
        var gridService = new GridService(arrayX, arrayY);
        var location = new Location(locationX, locationY);
        
        var tile = gridService.GetTile(location);
        
        Assert.Null(tile);
    }
    
    [Theory]
    [InlineData(5, 5, 1, 0)]
    [InlineData(5, 5, 0, 1)]
    [InlineData(5, 5, 4, 4)]
    
    public void GetTile_WithValidPosition_ReturnsCorrectLocation(int arrayX, int arrayY, int locationX, int locationY)
    {
        var gridService = new GridService(arrayX, arrayY);
        var location = new Location(locationX, locationY);
        
        var tile = gridService.GetTile(location);
        
        Assert.NotNull(tile);
        Assert.Equal(location, tile.Location);
    }

    [Theory]
    [InlineData(5, 5, -1, -3)]
    [InlineData(5, 5, 0, 10)]
    [InlineData(5, 5, 10, 0)]
    public void GetSurroundingTiles_WithInvalidTile_ThrowArgumentOutOfRangeException(int arrayX, int arrayY, int locationX, int locationY)
    {
        var gridService = new GridService(arrayX, arrayY);
        var location = new Location(locationX, locationY);
        
        Assert.Throws<ArgumentOutOfRangeException>(() => gridService.GetSurroundingTiles(location));
    }
    
    [Theory]
    [InlineData(5, 5, 0, 0)]
    [InlineData(5, 5, 0, 1)]
    [InlineData(5, 5, 1, 1)]
    public void GetSurroundingTiles_WithValidTile_ReturnList(int arrayX, int arrayY, int locationX, int locationY)
    {
        var gridService = new GridService(arrayX, arrayY);
        var location = new Location(locationX, locationY);
        
        var tiles = gridService.GetSurroundingTiles(location);
        
        Assert.True(tiles.Count > 0);
        foreach (var tile in tiles)
        {
            var deltaX = Math.Abs(location.X - tile.Location.X);
            var deltaY = Math.Abs(location.Y - tile.Location.Y);
            Assert.True(deltaX <= 1 &&
                        deltaY <= 1);
        }
    }
}