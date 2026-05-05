using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Class for all buildings in my database
/// </summary>
public class Building
{
    /// <summary>
    /// Unique building ID
    /// </summary>
    public int BuildingID {get; set;}
    
    /// <summary>
    /// Name of the building
    /// </summary>
    public string? BuildingName {get; set;}

    /// <summary>
    /// Building abbreviation 
    /// </summary>
    public string? Abbreviation {get; set;}
}