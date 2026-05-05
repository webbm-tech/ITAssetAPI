using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Equipment status table in database
/// </summary>
public class EquipmentStatus
{
    /// <summary>
    /// Unique status ID number
    /// </summary>
    public int EquipmentStatusID {get; set;}
    
    /// <summary>
    /// Status name
    /// </summary>
    [Required(ErrorMessage = "Status name is required.")]
    public required string StatusName {get; set;}

    /// <summary>
    /// Optional status description
    /// </summary>
    public string? StatusDescription {get; set;}
}