using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Class for the Equipment table in my database
/// </summary>
public class Equipment
{
    /// <summary>
    /// Unique equipment ID number
    /// </summary>
    public int EquipmentID {get; set;}   

    /// <summary>
    /// Equipment name
    /// </summary>
    public string? EquipmentName {get; set;}

    /// <summary>
    /// Equipment Mode (e.g. Latitude 5550)
    /// </summary>
    public string? EquipmentModel {get; set;}

    /// <summary>
    /// Equipemnt Serial number 
    /// </summary>
    public string? SerialNumber {get; set;}

    /// <summary>
    /// Dell specific service tag number
    /// </summary>
    public string? ServiceTag {get; set;}

    /// <summary>
    /// Any other ID number a specific brand may use
    /// </summary>
    public string? OtherIDNumber {get;set;}
    
    //Relational Data
    public int EquipmentTypeID {get;set;}
    public EquipmentType? EquipmentType {get; set;}

    public int EquipmentBrandID {get; set;}
    public EquipmentBrand? EquipmentBrand {get; set;}

    public int EquipmentStatusID {get; set;}
    public EquipmentStatus? EquipmentStatus {get; set;}

    public int LocationID {get; set;}
    public Location? Location {get; set;}
}