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
    [HttpGet]
    public ActionResult<IEnumerable<Equipment>> GetAllEquipment()
    {
        return Ok(equipmentRepository.GetAllEquipment());
    }

    [HttpGet("{equipmentID}")]
    public ActionResult<Equipment> GetEquipmentById(int equipmentID)
    {
        return Ok(equipmentRepository.GetEquipmentById(equipmentID));
    }

    [HttpGet("location/{locationID}")]
    public ActionResult<IEnumerable<Equipment>> GetEquipmentByLocation(int locationID)
    {
        return Ok(equipmentRepository.GetEquipmentByLocation(locationID));
    }

    [HttpGet("unassigned")]
    public ActionResult<IEnumerable<Equipment>> GetUnassignedEquipment()
    {
        return Ok(equipmentRepository.GetUnassignedEquipment());
    }

    [HttpPost]
    public ActionResult<Equipment> CreateEquipment(EquipmentCreateRequest request)
    {
        Equipment equipment = equipmentRepository.CreateEquipment(request);
        return CreatedAtAction(nameof(GetEquipmentById), new { equipmentID = equipment.EquipmentID }, equipment);
    }

    [HttpPut("{equipmentID}/status")]
    public ActionResult<Equipment> ChangeEquipmentStatusByID(int equipmentID, [FromBody] EquipmentStatusUpdateRequest request)
    {
        return Ok(equipmentRepository.ChangeEquipmentStatus(equipmentID, request));
    }
}

    /// <summary>
    /// Saves a new equipment to the database, given a valid EquipmentCreateRequest.
    /// </summary>
    /// <param name="request">The valid EquipmentCreateRequest to persist.</param>
    /// <returns>The created Equipment to return, with its ID.</returns>
//     [HttpPost]
//     public ActionResult<Equipment> CreateEquipment(EquipmentCreateRequest request)
//     {
//         try
//         {
//             Equipment equipment = equipmentRepository.CreateEquipment(request);
//             return CreatedAtAction("CreateEquipment", new { equipmentID = equipment.EquipmentID }, equipment);
//         }
//         catch (Exception ex)
//         {
//             return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
//         }
//     }

//  [HttpGet]
//     public ActionResult<IEnumerable<Equipment>> GetAllEquipment()
//     {
//         try
//         {
//             return Ok(equipmentRepository.GetAllEquipment());
//         }
//         catch (EntityNotFoundException ex)
//         {
//             return NotFound(ex.Message);
//         }
//         catch (Exception ex)
//         {
//             return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
//         }
//     }

//     [HttpGet("{equipmentID}")]
//     public ActionResult<Equipment> GetEquipmentById(int equipmentID)
//     {
//         try
//         {
//             var equipment = equipmentRepository.GetEquipmentById(equipmentID);
//             return Ok(equipment);
//         }
//         catch (EntityNotFoundException ex)
//         {
//             return NotFound(ex.Message);
//         }
//         catch (Exception ex)
//         {
//             return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
//         }
//     }

//     [HttpGet("location/{locationID}")]
//     public ActionResult<IEnumerable<Equipment>> GetEquipmentByLocation(int locationID)
//     {
//         try
//         {
//             var equipment = equipmentRepository.GetEquipmentByLocation(locationID);
//             return Ok(equipment);
//         }
//        catch (EntityNotFoundException ex)
//         {
//             return NotFound(ex.Message);
//         }
//         catch (Exception ex)
//         {
//             return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
//         }
//     }

//     [HttpGet("unassigned")]
//     public ActionResult<IEnumerable<Equipment>> GetUnassignedEquipment()
//     {
//         try
//         {
//             return Ok(equipmentRepository.GetUnassignedEquipment());
//         }
//         catch (EntityNotFoundException ex)
//         {
//             return NotFound(ex.Message);
//         }
//         catch (Exception ex)
//         {
//             return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
//         }
//     }

//     [HttpPut("{equipmentID}/status")]
//     public ActionResult<Equipment> ChangeEquipmentStatusByID(int equipmentID, [FromBody] EquipmentStatusUpdateRequest request)
//     {
//         try
//         {
//             var equipment = equipmentRepository.ChangeEquipmentStatus(equipmentID, request);
//             return Ok(equipment);
//         }
//        catch (EntityNotFoundException ex)
//         {
//             return NotFound(ex.Message);
//         }
//         catch (Exception ex)
//         {
//             return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
//         }
//     }
// }