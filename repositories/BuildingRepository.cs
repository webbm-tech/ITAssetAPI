using Microsoft.EntityFrameworkCore;

public class BuildingRepository
{
    private ITAssetDbContext iTAssetDbcontext;

    public BuildingRepository(ITAssetDbContext context)
    {
        this.iTAssetDbcontext = context;
    }

    /// <summary>
    /// Retrieves all buildings in the database.
    /// </summary>
    /// <returns>A list containing all buildings.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when no buildings exist in the database.</exception>
    public List<Building> GetAllBuildings()
    {
        var buildings = iTAssetDbcontext.Buildings.ToList();

        if (!buildings.Any())
            throw new EntityNotFoundException("No buildings were found.");

        return buildings;
    }

    /// <summary>
    /// Retrieves a building in the database by building ID.
    /// </summary>
    /// <param name="buildingID">The ID of the building.</param>
    /// <returns>A building.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when no building with the given ID exists.</exception>
    public Building GetBuildingById(int buildingID)
    {
        var building = iTAssetDbcontext.Buildings
            .FirstOrDefault(b => b.BuildingID == buildingID);

        if (building == null)
            throw new EntityNotFoundException($"Building with ID {buildingID} was not found.");

        return building;
    }

    /// <summary>
    /// Saves a new building to the database, given a valid BuildingCreateRequest.
    /// </summary>
    /// <param name="request">The valid BuildingCreateRequest to persist.</param>
    /// <returns>The created Building with its ID.</returns>
    public Building CreateBuilding(BuildingCreateRequest request)
    {
        Building building = new Building();
        building.BuildingName = request.BuildingName;
        building.Abbreviation = request.Abbreviation;

        iTAssetDbcontext.Buildings.Add(building);
        iTAssetDbcontext.SaveChanges();

        return building;
    }
}