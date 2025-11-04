using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MEdiaSaverEFDemo.Model;

public class RecentlyViewed
{
    public Guid MediaId { get; set; }           
    public DateTime TimeOfViewing { get; set; }
}
