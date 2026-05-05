using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Equipment type table in database
/// </summary>
public class EquipmentType
{
    /// <summary>
    /// Unique type ID number
    /// </summary>
    public int EquipmentTypeID {get; set;}

    /// <summary>
    /// Required type name (e.g. laptop, desktop etc.)
    /// </summary>
    [Required(ErrorMessage = "Type name is required.")]
    public required string TypeName {get; set;}

}