using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class LocationController : ControllerBase
{
    private LocationRepository locationRepository;

    public LocationController(LocationRepository locationRepository)
    {
        this.locationRepository = locationRepository;
    }

    /// <summary>
    /// Gets all locations.
    /// </summary>
    /// <returns>IEnumerable containing all locations.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when no locations exist in the database.</exception>
    [HttpGet]
    public ActionResult<IEnumerable<Location>> GetAllLocations()
    {
        return Ok(locationRepository.GetLocations());
    }

    /// <summary>
    /// Retrieves a location in the database by location ID.
    /// </summary>
    /// <param name="locationID">The ID of the location.</param>
    /// <returns>A location.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when no location with the given ID exists.</exception>
    [HttpGet("{locationID}")]
    public ActionResult<Location> GetLocationById(int locationID)
    {
        return Ok(locationRepository.GetLocationById(locationID));
    }

    /// <summary>
    /// Retrieves all locations in a specified building.
    /// </summary>
    /// <param name="buildingID">ID of the building requested.</param>
    /// <returns>IEnumerable containing all locations in a specified building.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when no locations exist for the given building ID.</exception>
    [HttpGet("building/{buildingID}")]
    public ActionResult<IEnumerable<Location>> GetLocationsByBuilding(int buildingID)
    {
        return Ok(locationRepository.GetLocationsByBuilding(buildingID));
    }

    /// <summary>
    /// Saves a new location to the database, given a valid LocationCreateRequest.
    /// </summary>
    /// <param name="request">The valid LocationCreateRequest to persist.</param>
    /// <returns>The created Location with its ID.</returns>
    [HttpPost]
    public ActionResult<Location> CreateLocation(LocationCreateRequest request)
    {
        if (!ModelState.IsValid)
            throw new InvalidInputException("Invalid location create request.", ModelState);

        Location location = locationRepository.CreateLocation(request);
        return CreatedAtAction(nameof(GetLocationById), new { locationID = location.LocationID }, location);
    }
}