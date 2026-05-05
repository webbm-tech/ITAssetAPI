using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// The request class used to create a new building
/// </summary>
public class BuildingCreateRequest
{
    /// <summary>
    /// Building name, a required field
    /// </summary>
    [Required(ErrorMessage = "Building name is required.")]
    public required string BuildingName {get; set;}
    
    /// <summary>
    /// Building abbreviation, a required field
    /// </summary>
    [Required(ErrorMessage = "Abbreviation is required.")]
    public required string Abbreviation {get; set;}
}