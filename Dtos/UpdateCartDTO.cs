using System.ComponentModel.DataAnnotations;

namespace IT_ELECTIVE_2_MIDTERM_H1_H2_H3.Dtos;

public class UpdateCartDTO
{
    [Required]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "New quantity is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
    public int NewQuantity { get; set; }
}