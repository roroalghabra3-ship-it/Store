using System;
using System.Collections.Generic;
using System.Linq;
using BusinessLogic.Exceptions;
using Model;
using BusinessLogic.Interfaces;

namespace BusinessLogic.Services
{
    public class CartService : ICartService
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly Dictionary<int, Cart> _carts = new();
        public CartService(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public Cart GetOrCreateCart(int userId)
        {
                if (!_carts.TryGetValue(userId, out var cart))
                {
                    cart = new Cart { UserId = userId };
                    _carts[userId] = cart;
                }
                return cart;
            }

        public Cart AddItem(int productId, int userId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero");
            var product = _productService.GetAllProducts().FirstOrDefault(p => p.Id == productId);
            if (product == null)
                throw new NoDataFoundException("Product not found");

            if (product.Quantity < quantity)
                throw new InvalidOperationException("Not enough stock for the product");

                var cart = GetOrCreateCart(userId);
                var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);

                if (existingItem != null)
                {
                    if (product.Quantity < existingItem.Quantity + quantity)
                        throw new InvalidOperationException("Not enough stock to increase quantity");
                    existingItem.Quantity += quantity;
                }
                else
                {
                    cart.Items.Add(new CartItem
                    {
                        ProductId = productId,
                        Quantity = quantity,
                        UnitPrice = product.Price,
                        Name = product.Name,
                    });
                }
                cart.LastUpdated = DateTime.Now;
                return cart;
        }

        public bool RemoveItem(int productId, int userId)
        {
                if (!_carts.TryGetValue(userId, out var cart))
                    return false;
                var item = cart.Items.FirstOrDefault(x => x.ProductId == productId);
                if (item == null) return false;
                cart.Items.Remove(item);
                cart.LastUpdated = DateTime.Now;
                return true;
        }

        public bool UpdateItem(int userId, int productId, int quantity)
        {
            if (quantity < 0)
                throw new ArgumentException("Quantity must be zero or greater");
                if (!_carts.TryGetValue(userId, out var cart))
                    return false;
                var item = cart.Items.FirstOrDefault(x => x.ProductId == productId);
                if (item == null)
                    return false;
                var product = _productService.GetAllProducts().FirstOrDefault(p => p.Id == productId);
                if (product == null)
                    throw new NoDataFoundException("Product not found");

                if (quantity > product.Quantity)
                    throw new InvalidOperationException("Insufficient stock for the requested quantity");
                if (quantity == 0)
                {
                    cart.Items.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
                cart.LastUpdated = DateTime.Now;
                return true;
        }

        public bool ClearCart(int userId)
        {
                if (!_carts.TryGetValue(userId, out var cart))
                    return false;
                cart.Items.Clear();
                cart.LastUpdated = DateTime.Now;
                return true;
        }
        public CartSummary CalculateTotal(int userId)
        {
                var cartSummary = new CartSummary();
                if (!_carts.TryGetValue(userId, out var cart))
                    return new CartSummary();
                cartSummary.TotalItems = cart.Items.Sum(x => x.Quantity);
                cartSummary.SubTotal = cart.Items.Sum(item => item.Quantity * item.UnitPrice);
                cartSummary.TotalPrice = cartSummary.SubTotal;
                cartSummary.Items = cart.Items.ToList();
                return cartSummary;
        }
    }
}
