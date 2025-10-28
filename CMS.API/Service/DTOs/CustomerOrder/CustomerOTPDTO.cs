using System.ComponentModel.DataAnnotations;

namespace CMS.Service.DTOs.CustomerOrder;

public class CustomerOTPDTO
{
    [Required]
    public int CustomerOrderId { get; set; }
    [Required]
    public string OTP { get; set; } = string.Empty;
}
