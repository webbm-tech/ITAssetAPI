using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Class used to create a new location (relational table)
/// </summary>
public class LocationCreateRequest
{
    /// <summary>
    /// Building ID number
    /// </summary>
    public int BuildingID { get; set; }

    /// <summary>
    /// Room type ID
    /// </summary>
    public int RoomTypeID { get; set; }

    /// <summary>
    /// Room number
    /// </summary>
    [Required(ErrorMessage = "Room number is required.")]
    public required string RoomNumber { get; set; }
}