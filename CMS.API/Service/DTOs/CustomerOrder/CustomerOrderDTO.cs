using System.ComponentModel.DataAnnotations;

namespace CMS.Service.DTOs.CustomerOrder;

public sealed class CustomerOrderDTO
{
    public int CustomerOrderId { get; set; }
    [Required(ErrorMessage = "Customer name is required")]
    public string CustomerName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Customer phone number is required")]
    public string CustomerPhoneNo { get; set; } = string.Empty;
    [Required(ErrorMessage = "CUstomer email is required")]
    public string CustomerEmail { get; set; } = string.Empty;
    public string OTP { get; set; } = string.Empty;
}
