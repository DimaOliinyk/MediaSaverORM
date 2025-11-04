using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MEdiaSaverEFDemo.Model;

public class Media
{
    [Key]
    public Guid MediaId { get; set; }
    public string MediaPath { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }        // Optional Value
    public int ViewsCount { get; set; }
    public DateTime DateOfCreation { get; set; }
    public List<MediaTag> Tags { get; set; } = new();
}

public class Video : Media
{
    public string? PathToThumbnail { get; set; }
}