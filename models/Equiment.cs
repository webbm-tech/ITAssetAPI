using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Class for the Equipment table in my database
/// </summary>
public class Equipment
{
    public int EquipmentID {get; set;}   
    public string? EquipmentName {get; set;} 
    public string? EquipmentModel {get; set;}  // Equipment Mode (e.g. Latitude 5550)
    public string? SerialNumber {get; set;}  
    public string? ServiceTag {get; set;}   // Dell specific service tag number    
    public string? OtherIDNumber {get;set;} // Any other ID number a specific brand may use
    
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