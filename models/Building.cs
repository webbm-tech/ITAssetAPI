using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Class for all buildings in my database
/// </summary>
public class Building
{
    public int BuildingID {get; set;}
    public string? BuildingName {get; set;}
    public string? Abbreviation {get; set;}
}