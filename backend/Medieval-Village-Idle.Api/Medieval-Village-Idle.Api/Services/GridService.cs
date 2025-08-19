using Medieval_Village_Idle.Api.Models;

namespace Medieval_Village_Idle.Api.Services;

public class GridService
{
    public Tile[,] Grid { get; set; }

    public GridService()
    {
        Grid = new Tile[4, 4];
    }

    public bool LocationIsValid(Location location)
    {
        if (location.X >= 0 &&
            location.X < Grid.GetLength(0) &&
            location.Y >= 0 &&
            location.Y < Grid.GetLength(1))
        {
            return true;
        }
        return false;
    }

    public Tile? GetTile(Location location)
    {
        if (LocationIsValid(location))
            return Grid[location.X, location.Y];
        return null;
    }

    public List<Tile> GetSurroundingTiles(Location location)
    {
        var possibleSurroundingLocations = new List<Location>();
        possibleSurroundingLocations.Add(new Location(location.X + 1,  location.Y));
        possibleSurroundingLocations.Add(new Location(location.X - 1, location.Y));
        possibleSurroundingLocations.Add(new Location(location.X, location.Y + 1));
        possibleSurroundingLocations.Add(new Location(location.X, location.Y - 1));
        
        var validatedSurroundingTiles = new List<Tile>();

        foreach (var possibleLocation in possibleSurroundingLocations)
        {
            if (LocationIsValid(possibleLocation))
            {
                validatedSurroundingTiles.Add(Grid[possibleLocation.X, possibleLocation.Y]);
            }
        }
        return validatedSurroundingTiles;
    }
}