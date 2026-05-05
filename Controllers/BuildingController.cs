using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class BuildingController : ControllerBase
{
    private BuildingRepository buildingRepository;

    public BuildingController(BuildingRepository buildingRepository)
    {
        this.buildingRepository = buildingRepository;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Building>> GetAllBuildings()
    {
        return Ok(buildingRepository.GetAllBuildings());
    }

    [HttpGet("{buildingID}")]
    public ActionResult<Building> GetBuildingById(int buildingID)
    {
        return Ok(buildingRepository.GetBuildingById(buildingID));
    }

    [HttpPost]
    public ActionResult<Building> CreateBuilding(BuildingCreateRequest request)
    {
        if (!ModelState.IsValid)
            throw new InvalidInputException("Invalid building create request.", ModelState);

        Building building = buildingRepository.CreateBuilding(request);
        return CreatedAtAction(nameof(GetBuildingById), new { buildingID = building.BuildingID }, building);
    }
}