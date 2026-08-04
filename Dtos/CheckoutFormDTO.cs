using System.ComponentModel.DataAnnotations;

namespace IT_ELECTIVE_2_MIDTERM_H1_H2_H3.Dtos
{
    public class CheckoutFormDTO
    {
        [Required(ErrorMessage = "Customer Name is required")]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string? CustomerEmail { get; set; }
    }
}