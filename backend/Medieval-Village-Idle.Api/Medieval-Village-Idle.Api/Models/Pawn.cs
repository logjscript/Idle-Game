using Medieval_Village_Idle.Api.Models.Enums;

namespace Medieval_Village_Idle.Api.Models;

public class Pawn
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Gender Gender { get; set; }
    public PawnClass PawnClass { get; set; }
    
    public Location Location { get; set; }
    
    public Pawn(int id, string name, Gender gender, PawnClass pawnClass, Location location)
    {
        Id = id;
        Name = name;
        Gender = gender;
        PawnClass = pawnClass;
    }

}