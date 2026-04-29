using Microsoft.EntityFrameworkCore;

public class EquipmentRepository
{
    private ITAssetDbContext iTAssetDbcontext;

    public EquipmentRepository(ITAssetDbContext context)
    {
        this.iTAssetDbcontext = context;
    }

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

    public List<Equipment> GetUnassignedEquipment()
    {
        var equipment = iTAssetDbcontext.Equipment
            .Include(e => e.EquipmentType)
            .Include(e => e.EquipmentBrand)
            .Include(e => e.EquipmentStatus)
            .Where(e => e.LocationID == null)
            .ToList();
    
        if (!equipment.Any())
            throw new EntityNotFoundException($"All equipment has been assigned.");
        
        return equipment;
    }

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

    public Equipment? ChangeEquipmentStatus(int equipmentID, EquipmentStatusUpdateRequest request)
    {
        var equipment = iTAssetDbcontext.Equipment
            .FirstOrDefault(e => e.EquipmentID == equipmentID);

        if (equipment == null)
            return null;

        equipment.EquipmentStatusID = request.EquipmentStatusID;
        iTAssetDbcontext.SaveChanges();

        return equipment;
    }
}