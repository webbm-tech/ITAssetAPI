using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

[ApiController]
[Route("[controller]")]
public class BuildingController : ControllerBase
{
    private BuildingRepository buildingRepository;

    public BuildingController(BuildingRepository buildingRepository)
    {
        this.buildingRepository = buildingRepository;
    }

    /// <summary>
    /// Gets all buildings 
    /// </summary>
    /// <returns> List of all buildings </returns>
    [HttpGet]
    public ActionResult<IEnumerable<Building>> GetAllBuildings()
    {
        return Ok(buildingRepository.GetAllBuildings());
    }

    /// <summary>
    /// Gets a specific building requested by ID
    /// </summary>
    /// <param name="buildingID"> The ID of the building requested</param>
    /// <returns> A building </returns>
    [HttpGet("{buildingID}")]
    public ActionResult<Building> GetBuildingById(int buildingID)
    {
        return Ok(buildingRepository.GetBuildingById(buildingID));
    }

    /// <summary>
    /// Creates a new building in the database
    /// </summary>
    /// <param name="request"> Using the Buidling Creates request </param>
    /// <returns> New building </returns>
    /// <exception cref="InvalidInputException"></exception>
    [HttpPost]
    public ActionResult<Building> CreateBuilding(BuildingCreateRequest request)
    {
        if (!ModelState.IsValid)
            throw new InvalidInputException("Invalid building create request.", ModelState);

        Building building = buildingRepository.CreateBuilding(request);
        return CreatedAtAction(nameof(GetBuildingById), new { buildingID = building.BuildingID }, building);
    }
}