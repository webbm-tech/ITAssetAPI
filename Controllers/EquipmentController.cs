using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class EquipmentController : ControllerBase
{
    private EquipmentRepository equipmentRepository;

    public EquipmentController(EquipmentRepository equipmentRepository)
    {
        this.equipmentRepository = equipmentRepository;
    }

    /// <summary>
    /// Get all equipment from the database
    /// </summary>
    /// <returns> an IEnumerable of equipment </returns>
    [HttpGet]
    public ActionResult<IEnumerable<Equipment>> GetAllEquipment()
    {
        return Ok(equipmentRepository.GetAllEquipment());
    }

    /// <summary>
    /// Search for a specific piece of equipment by ID.
    /// </summary>
    /// <param name="equipmentID"> The unique ID of the equipment. </param>
    /// <returns> A record of a specific piece of equipment. </returns>
    [HttpGet("{equipmentID}")]
    public ActionResult<Equipment> GetEquipmentById(int equipmentID)
    {
        return Ok(equipmentRepository.GetEquipmentById(equipmentID));
    }

    /// <summary>
    /// Get all eqipment at a specific location
    /// </summary>
    /// <param name="locationID"> The unique ID of the location. </param>
    /// <returns> An IEnumberable of the Equipment in the specific room. </returns>
    [HttpGet("location/{locationID}")]
    public ActionResult<IEnumerable<Equipment>> GetEquipmentByLocation(int locationID)
    {
        return Ok(equipmentRepository.GetEquipmentByLocation(locationID));
    }

    /// <summary>
    /// Get all equipment that doesn't have a location assigned to it.
    /// </summary>
    /// <returns> an IEnumberable of equipment considered "unassigned". </returns>
    [HttpGet("unassigned")]
    public ActionResult<IEnumerable<Equipment>> GetUnassignedEquipment()
    {
        return Ok(equipmentRepository.GetUnassignedEquipment());
    }

    /// <summary>
    /// Create a new piece of equipment
    /// </summary>
    /// <param name="request"> Using the create equipment request class. </param>
    /// <returns> The new equipment record. </returns>
    [HttpPost]
    public ActionResult<Equipment> CreateEquipment(EquipmentCreateRequest request)
    {
        Equipment equipment = equipmentRepository.CreateEquipment(request);
        return CreatedAtAction(nameof(GetEquipmentById), new { equipmentID = equipment.EquipmentID }, equipment);
    }

    /// <summary>
    /// Updates the status of a specific peice of equipment.
    /// </summary>
    /// <param name="equipmentID"> The unique ID of the equipment. </param>
    /// <param name="request"> Using the Equipment Status Request class </param>
    /// <returns> The updated eqipment record. </returns>
    [HttpPut("{equipmentID}/status")]
    public ActionResult<Equipment> ChangeEquipmentStatusByID(int equipmentID, [FromBody] EquipmentStatusUpdateRequest request)
    {
        return Ok(equipmentRepository.ChangeEquipmentStatus(equipmentID, request));
    }
}
