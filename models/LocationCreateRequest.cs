using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Class used to create a new location (relational table)
/// </summary>
public class LocationCreateRequest
{
    public int BuildingID { get; set; }
    public int RoomTypeID { get; set; }

    [Required(ErrorMessage = "Room number is required.")]
    public required string RoomNumber { get; set; }
}