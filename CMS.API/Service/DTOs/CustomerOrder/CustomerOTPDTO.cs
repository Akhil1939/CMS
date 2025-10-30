using System.ComponentModel.DataAnnotations;

namespace CMS.Service.DTOs.CustomerOrder;

public class CustomerOTPDTO
{
    [Required(ErrorMessage = "Customer order id is required")]
    public int CustomerOrderId { get; set; }
    [Required(ErrorMessage = "OTP is required")]
    public string OTP { get; set; } = string.Empty;
}
