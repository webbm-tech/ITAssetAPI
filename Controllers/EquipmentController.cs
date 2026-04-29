using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class EquipmentController : ControllerBase
{
    private EquipmentRepository equipmentRepository;

    public EquipmentController(EquipmentRepository equipmentRepository)
    {
        this.equipmentRepository = equipmentRepository;
    }

    // your action methods go here

    /// <summary>
    /// Saves a new equipment to the database, given a valid EquipmentCreateRequest.
    /// </summary>
    /// <param name="request">The valid EquipmentCreateRequest to persist.</param>
    /// <returns>The created Equipment to return, with its ID.</returns>
    [HttpPost]
    public ActionResult<Equipment> CreateEquipment(EquipmentCreateRequest request)
    {
        try
        {
            Equipment equipment = equipmentRepository.CreateEquipment(request);
            return CreatedAtAction("CreateEquipment", new { equipmentID = equipment.EquipmentID }, equipment);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
        }
    }

 [HttpGet]
    public ActionResult<IEnumerable<Equipment>> GetAllEquipment()
    {
        try
        {
            return Ok(equipmentRepository.GetAllEquipment());
        }
        catch (EntityNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
        }
    }

    [HttpGet("{equipmentID}")]
    public ActionResult<Equipment> GetEquipmentById(int equipmentID)
    {
        try
        {
            var equipment = equipmentRepository.GetEquipmentById(equipmentID);
            return Ok(equipment);
        }
        catch (EntityNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
        }
    }

    [HttpGet("location/{locationID}")]
    public ActionResult<IEnumerable<Equipment>> GetEquipmentByLocation(int locationID)
    {
        try
        {
            var equipment = equipmentRepository.GetEquipmentByLocation(locationID);
            return Ok(equipment);
        }
       catch (EntityNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
        }
    }

    [HttpGet("unassigned")]
    public ActionResult<IEnumerable<Equipment>> GetUnassignedEquipment()
    {
        try
        {
            return Ok(equipmentRepository.GetUnassignedEquipment());
        }
        catch (EntityNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
        }
    }

    [HttpPut("{equipmentID}/status")]
    public ActionResult<Equipment> ChangeEquipmentStatusByID(int equipmentID, [FromBody] EquipmentStatusUpdateRequest request)
    {
        try
        {
            var equipment = equipmentRepository.ChangeEquipmentStatus(equipmentID, request);
            return Ok(equipment);
        }
       catch (EntityNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
        }
    }
}