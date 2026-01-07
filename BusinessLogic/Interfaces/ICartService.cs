using Model;
using System.Collections.Generic;

namespace BusinessLogic.Interfaces
{
    public interface ICartService
    {
        Cart GetOrCreateCart(int userId);
        Cart AddItem(int productId, int userId, int quantity);
        bool RemoveItem(int productId, int userId);
        bool UpdateItem(int userId, int productId, int quantity);
        bool ClearCart(int userId);
        CartSummary CalculateTotal(int userId);
    }
}
