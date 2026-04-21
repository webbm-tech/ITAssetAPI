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
        return iTAssetDbcontext.Equipment
            .Include(e => e.EquipmentType)
            .Include(e => e.EquipmentBrand)
            .Include(e => e.EquipmentStatus)
            .Include(e => e.Location)
                .ThenInclude(l => l.Building)
            .Include(e => e.Location)
                .ThenInclude(l => l.RoomType)
            .ToList();
    }

    public Equipment? GetEquipmentById(int equipmentID)
    {
        return iTAssetDbcontext.Equipment
            .Include(e => e.EquipmentType)
            .Include(e => e.EquipmentBrand)
            .Include(e => e.EquipmentStatus)
            .Include(e => e.Location)
                .ThenInclude(l => l.Building)
            .Include(e => e.Location)
                .ThenInclude(l => l.RoomType)
            .FirstOrDefault(e => e.EquipmentID == equipmentID);
    }

    public List<Equipment> GetEquipmentByLocation(int locationID)
    {
        return iTAssetDbcontext.Equipment
            .Include(e => e.EquipmentType)
            .Include(e => e.EquipmentBrand)
            .Include(e => e.EquipmentStatus)
            .Include(e => e.Location)
                .ThenInclude(l => l.Building)
            .Include(e => e.Location)
                .ThenInclude(l => l.RoomType)
            .Where(e => e.LocationID == locationID)
            .ToList();
    }

    public List<Equipment> GetUnassignedEquipment()
    {
        return iTAssetDbcontext.Equipment
            .Include(e => e.EquipmentType)
            .Include(e => e.EquipmentBrand)
            .Include(e => e.EquipmentStatus)
            .Where(e => e.LocationID == null)
            .ToList();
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
            .Include(e => e.EquipmentType)
            .Include(e => e.EquipmentBrand)
            .Include(e => e.EquipmentStatus)
            .Include(e => e.Location)
            .FirstOrDefault(e => e.EquipmentID == equipmentID);

        if (equipment == null)
            return null;

        equipment.EquipmentStatusID = request.EquipmentStatusID;
        iTAssetDbcontext.SaveChanges();

        return equipment;
    }
}