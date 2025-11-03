using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CMS.Service.DTOs.Resturant;

public sealed record ResturantDTO
{
    [Required(ErrorMessage = "Restaurant name is required")]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public IFormFile? LogoURL { get; set; }
}
