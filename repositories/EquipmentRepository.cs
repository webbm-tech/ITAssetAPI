using Microsoft.EntityFrameworkCore;

public class EquipmentRepository
{
    private ITAssetDbContext iTAssetDbcontext;

    public EquipmentRepository(ITAssetDbContext context)
    {
        this.iTAssetDbcontext = context;
    }

    /// <summary>
    /// Retrieves all equipment records in the database.
    /// </summary>
    /// <returns>A list containing all equipment records with related type, brand, status, and location data.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when no equipment records exist in the database.</exception>
    public List<Equipment> GetAllEquipment()
    {
        var equipment = iTAssetDbcontext.Equipment
            .Include(e => e.EquipmentType)
            .Include(e => e.EquipmentBrand)
            .Include(e => e.EquipmentStatus)
            .Include(e => e.Location)
                .ThenInclude(l => l.Building)
            .Include(e => e.Location)
                .ThenInclude(l => l.RoomType)
            .ToList();

        if (!equipment.Any())
            throw new EntityNotFoundException("No equipment records were found.");

        return equipment;
    }

    /// <summary>
    /// Retrieves a single equipment record from the database by equipment ID.
    /// </summary>
    /// <param name="equipmentID">The ID of the equipment to retrieve.</param>
    /// <returns>The equipment record with related type, brand, status, and location data.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when no equipment with the given ID exists.</exception>
    public Equipment GetEquipmentById(int equipmentID)
    {
        var equipment = iTAssetDbcontext.Equipment
            .Include(e => e.EquipmentType)
            .Include(e => e.EquipmentBrand)
            .Include(e => e.EquipmentStatus)
            .Include(e => e.Location)
                .ThenInclude(l => l.Building)
            .Include(e => e.Location)
                .ThenInclude(l => l.RoomType)
            .FirstOrDefault(e => e.EquipmentID == equipmentID);

        if (equipment == null)
            throw new EntityNotFoundException($"Equipment with ID {equipmentID} was not found.");

        return equipment;
    }

    /// <summary>
    /// Retrieves all equipment records assigned to a specified location.
    /// </summary>
    /// <param name="locationID">The ID of the location to filter equipment by.</param>
    /// <returns>A list of equipment records assigned to the specified location.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when no equipment is found at the given location ID.</exception>
    public List<Equipment> GetEquipmentByLocation(int locationID)
    {
        var equipment = iTAssetDbcontext.Equipment
            .Include(e => e.EquipmentType)
            .Include(e => e.EquipmentBrand)
            .Include(e => e.EquipmentStatus)
            .Include(e => e.Location)
                .ThenInclude(l => l.Building)
            .Include(e => e.Location)
                .ThenInclude(l => l.RoomType)
            .Where(e => e.LocationID == locationID)
            .ToList();

        if (!equipment.Any())
            throw new EntityNotFoundException($"No equipment found at Location ID {locationID}.");

        return equipment;
    }

    /// <summary>
    /// Retrieves all equipment records that have not been assigned to a location.
    /// </summary>
    /// <returns>A list of unassigned equipment records with related type, brand, and status data.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when all equipment has been assigned to a location.</exception>
    public List<Equipment> GetUnassignedEquipment()
    {
        var equipment = iTAssetDbcontext.Equipment
            .Include(e => e.EquipmentType)
            .Include(e => e.EquipmentBrand)
            .Include(e => e.EquipmentStatus)
            .Where(e => e.LocationID == null)
            .ToList();

        if (!equipment.Any())
            throw new EntityNotFoundException("All equipment has been assigned to a location.");

        return equipment;
    }

    /// <summary>
    /// Saves a new equipment record to the database, given a valid EquipmentCreateRequest.
    /// </summary>
    /// <param name="request">The valid EquipmentCreateRequest to persist.</param>
    /// <returns>The created Equipment record with its generated ID.</returns>
    public Equipment CreateEquipment(EquipmentCreateRequest request)
    {
        Equipment equipment = new Equipment();
        equipment.EquipmentName = request.EquipmentName;
        equipment.EquipmentModel = request.EquipmentModel;
        equipment.SerialNumber = request.SerialNumber;
        equipment.ServiceTag = request.ServiceTag;
        equipment.OtherIDNumber = request.OtherIDNumber;
        equipment.EquipmentTypeID = request.EquipmentTypeID;
        equipment.EquipmentBrandID = request.EquipmentBrandID;
        equipment.EquipmentStatusID = request.EquipmentStatusID;
        equipment.LocationID = request.LocationID;

        iTAssetDbcontext.Equipment.Add(equipment);
        iTAssetDbcontext.SaveChanges();

        return equipment;
    }

    /// <summary>
    /// Updates the status of an existing equipment record.
    /// </summary>
    /// <param name="equipmentID">The ID of the equipment record to update.</param>
    /// <param name="request">The valid EquipmentStatusUpdateRequest containing the new status ID.</param>
    /// <returns>The updated Equipment record.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when no equipment with the given ID exists.</exception>
    public Equipment ChangeEquipmentStatus(int equipmentID, EquipmentStatusUpdateRequest request)
    {
        var equipment = iTAssetDbcontext.Equipment
            .FirstOrDefault(e => e.EquipmentID == equipmentID);

        if (equipment == null)
            throw new EntityNotFoundException($"Equipment with ID {equipmentID} was not found.");

        equipment.EquipmentStatusID = request.EquipmentStatusID;
        iTAssetDbcontext.SaveChanges();

        return equipment;
    }
}