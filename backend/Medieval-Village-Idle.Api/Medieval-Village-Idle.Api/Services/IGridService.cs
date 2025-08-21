using Medieval_Village_Idle.Api.Models;

namespace Medieval_Village_Idle.Api.Services;

public interface IGridService
{
    void InitializeGrid(int arrayX, int arrayY);
    bool LocationIsValid(Location location);
    Tile? GetTile(Location location);
    List<Tile> GetSurroundingTiles(Location location);
}