using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagement.Api.Core.Entitites;

[Table("Hotels",Schema = "Main")]
public class Hotel : BaseEntity
{
    [Required]
    public required string Name { get; set; }

    public string? Address { get; set; }

    public string? PhoneNumber { get; set; }

    [Range(1, 5)]
    public int Stars { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }
}
