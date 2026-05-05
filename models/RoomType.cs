using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Class for Room type table in database
/// </summary>
public class RoomType
{
    /// <summary>
    /// Unique room type ID
    /// </summary>
    public int RoomTypeID {get; set;}

    /// <summary>
    /// Room type description (e.g. Classroom)
    /// </summary>
    [Required(ErrorMessage = "Room type description is required.")]
    public required string RoomTypeDescription {get; set;}

}