using Medieval_Village_Idle.Api.Models.Enums;

namespace Medieval_Village_Idle.Api.Models;

public class Tile
{
    public Location Location { get; set; }
    public Terrain Terrain { get; set; }
    public bool IsPassable { get; set; }

    public Tile(Location location)
    {
        Location = location;
    }
}