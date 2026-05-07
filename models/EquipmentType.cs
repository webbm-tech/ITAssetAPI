using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Equipment type table in database
/// </summary>
public class EquipmentType
{
    public int EquipmentTypeID {get; set;}

    [Required(ErrorMessage = "Type name is required.")]
    public required string TypeName {get; set;}

}