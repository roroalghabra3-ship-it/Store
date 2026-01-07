using Model;
public class CartSummary
{
    public int TotalItems { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TotalPrice { get; set; }
    public List<CartItem> Items { get; set; }
}
