namespace IT_ELECTIVE_2_MIDTERM_H1_H2_H3.Models;

public class Transaction
{
    public int TransactionId { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string CustomerName { get; set; } = string.Empty;
    public string? CustomerEmail { get; set; }
    public decimal TotalAmount { get; set; }
    public List<CartItem> PurchasedItems { get; set; } = new();
}