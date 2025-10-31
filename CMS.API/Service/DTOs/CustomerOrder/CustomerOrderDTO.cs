using System.ComponentModel.DataAnnotations;

namespace CMS.Service.DTOs.CustomerOrder;

public sealed class CustomerOrderDTO
{
    public int CustomerOrderId { get; set; }
    [Required(ErrorMessage = "Customer name is required")]
    [MaxLength(70, ErrorMessage = "Customer name should not be more then 70 character")]
    public string CustomerName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Customer phone number is required")]
    [MaxLength(100, ErrorMessage = "Customer name should not be more then 100 character")]
    public string CustomerPhoneNo { get; set; } = string.Empty;
    [Required(ErrorMessage = "CUstomer email is required")]
    public string CustomerEmail { get; set; } = string.Empty;
    public string OTP { get; set; } = string.Empty;
}
