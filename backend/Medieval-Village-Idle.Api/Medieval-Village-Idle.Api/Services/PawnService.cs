using Medieval_Village_Idle.Api.Models;

namespace Medieval_Village_Idle.Api.Services;

public class PawnService : IPawnService
{
    public bool CanPawnMoveToLocation(Pawn pawn, Location location, int validMoveDistance)
    {
        var deltaX = Math.Abs(pawn.Location.X - location.X);
        var deltaY = Math.Abs(pawn.Location.Y - location.Y);

        if (deltaX > validMoveDistance || deltaY > validMoveDistance)
            return false;
        if (deltaX == validMoveDistance && deltaY == validMoveDistance)
            return false;
        return true;
    }

    public Pawn MovePawn(Pawn pawn, Location location)
    {
        pawn.Location = location;
        return pawn;
    }
}