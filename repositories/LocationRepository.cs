using Microsoft.EntityFrameworkCore;

public class LocationRepository
{
    private ITAssetDbContext iTAssetDbcontext;

    public LocationRepository(ITAssetDbContext context)
    {
        this.iTAssetDbcontext = context;
    }

    /// <summary>
    /// Retrieves all locations in the database. 
    /// </summary>
    /// <returns>A IEnumerable containing all locations.</returns>
    public IEnumerable<Location> GetLocations()
    {
        var locations = iTAssetDbcontext.Locations
            .Include(location => location.Building)
            .Include(location => location.RoomType)
            .ToList();

        if (!locations.Any())
            throw new EntityNotFoundException("No locations were found.");

        return locations;
    }

    /// <summary>
    /// Retreives a location in the database by location ID
    /// </summary>
    /// <param name="locationID"> The ID of the location </param>
    /// <returns> a location</returns>
    public Location GetLocationById(int locationID)
    {
        var location = iTAssetDbcontext.Locations
            .Include(l => l.Building)
            .Include(l => l.RoomType)
            .FirstOrDefault(l => l.LocationID == locationID);

        if (location == null)
            throw new EntityNotFoundException($"Location with ID {locationID} was not found.");

        return location;
    }


    /// <summary>
    /// Retreives all locations in a specified building
    /// </summary>
    /// <param name="buildingID"> ID of the buildng requested</param>
    /// <returns>A IEnumerable containing all of the locations in a specified building</returns>
    public IEnumerable<Location> GetLocationsByBuilding(int buildingID)
    {
        var locations = iTAssetDbcontext.Locations
            .Where(l => l.BuildingID == buildingID)
            .Include(l => l.Building)
            .Include(l => l.RoomType)
            .ToList();

        if (!locations.Any())
            throw new EntityNotFoundException($"No locations found for Building ID {buildingID}.");

        return locations;
    }


    /// <summary>
    /// Saves a new location to the database, given a valid LocationCreateRequest.
    /// </summary>
    /// <param name="request">The valid LocationCreateRequest to persist.</param>
    /// <returns>The created Location to return, with its ID.</returns>
    public Location CreateLocation(LocationCreateRequest request)
    {
        // Map our request to our internal Location
        Location location = new Location();
        location.RoomNumber = request.RoomNumber;
        location.BuildingID = request.BuildingID;
        location.RoomTypeID = request.RoomTypeID;

        // Save location to the database
        iTAssetDbcontext.Locations.Add(location);
        iTAssetDbcontext.SaveChanges();

        return location;
    }


}