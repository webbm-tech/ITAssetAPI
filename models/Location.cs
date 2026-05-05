using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Location table in database
/// </summary>
public class Location
{
    /// <summary>
    /// Unique location ID number
    /// </summary>
    public int LocationID {get; set;} // Primary Key

    /// <summary>
    /// Room number
    /// </summary>
    public string? RoomNumber {get; set;}

    //Relational Data
    
    /// <summary>
    /// ID of building 
    /// </summary>
    public int BuildingID {get; set;}
    public Building? Building {get; set;}

    /// <summary>
    /// ID of room type
    /// </summary>
    public int RoomTypeID {get; set;}
    public RoomType? RoomType {get; set;}
    

}