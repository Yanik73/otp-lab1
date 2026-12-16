namespace AthleteHousing.Data;

// Одно размещение даёт по одной строке в каждом представлении.
public sealed record CheckInOperation(Guid PlacementId, Guid RoomId, DateOnly Date);
public sealed record CheckOutOperation(Guid PlacementId, Guid RoomId, DateOnly Date);
