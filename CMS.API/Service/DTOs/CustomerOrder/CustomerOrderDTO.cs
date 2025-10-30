using System.ComponentModel.DataAnnotations;

namespace CMS.Service.DTOs.CustomerOrder;

public sealed class CustomerOrderDTO
{
    public int CustomerOrderId { get; set; }
    [Required]
    public string CustomerName { get; set; } = string.Empty;
    [Required]
    public string CustomerPhoneNo { get; set; } = string.Empty;
    [Required]
    public string CustomerEmail { get; set; } = string.Empty;
    public string OTP { get; set; } = string.Empty;
}
