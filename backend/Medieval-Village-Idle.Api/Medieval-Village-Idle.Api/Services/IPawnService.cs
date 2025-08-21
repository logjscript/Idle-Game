using Medieval_Village_Idle.Api.Models;

namespace Medieval_Village_Idle.Api.Services;

public interface IPawnService
{
    bool CanPawnMoveToLocation(Pawn pawn, Location location, int validMoveDistance);
    Pawn MovePawn(Pawn pawn, Location location);
}