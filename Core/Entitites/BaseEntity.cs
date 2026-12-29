using System.ComponentModel.DataAnnotations;

namespace HotelManagement.Api.Core.Entitites;

public abstract class BaseEntity
{
    [Key]
    public int Id { get; set; }
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; }
}
