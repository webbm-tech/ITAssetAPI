using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Equipment Brand table in database
/// </summary>
public class EquipmentBrand
{
    /// <summary>
    /// Unique brand ID
    /// </summary>
    public int EquipmentBrandID {get; set;}

    /// <summary>
    /// Brand name
    /// </summary>
    public string? BrandName {get; set;}

    //Possibility of adding additional information here like specific brand rep or contact information
}