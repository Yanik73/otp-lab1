using AthleteHousing.Core.Entities;

namespace AthleteHousing.Core.Repositories;

public interface IPlacementRepository
{
    IReadOnlyList<Placement> GetAll();
    void Add(Placement placement);
}
