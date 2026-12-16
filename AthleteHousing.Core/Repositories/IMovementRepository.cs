namespace AthleteHousing.Core.Repositories;

public sealed record RoomMovement(Guid RoomId, string Hotel, string Number, DateOnly Date, bool IsCheckIn);

public interface IMovementRepository
{
    IReadOnlyList<RoomMovement> GetForPeriod(DateOnly start, DateOnly end);
}
