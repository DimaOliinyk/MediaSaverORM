using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MEdiaSaverEFDemo.Model;

public class MediaTag
{
    [Key]       // Annotation
    public Guid TagId { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = null!;       // Length Constraint

    public List<Media> Media { get; set; } = new(); //Conventions
}
