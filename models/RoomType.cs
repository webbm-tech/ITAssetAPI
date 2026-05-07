using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Class for Room type table in database
/// </summary>
public class RoomType
{
    public int RoomTypeID {get; set;}

    [Required(ErrorMessage = "Room type description is required.")]
    public required string RoomTypeDescription {get; set;}

}