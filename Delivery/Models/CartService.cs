using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Models
{
    public static class CartService
    {
        private static List<CartItem> _cartItems = new List<CartItem>();

        // Событие для уведомления об изменении корзины
        public static event Action CartChanged;

        public static List<CartItem> GetCartItems()
        {
            return _cartItems.ToList();
        }

        public static void AddToCart(CartItem item)
        {
            var existingItem = _cartItems.FirstOrDefault(i => i.ProductID == item.ProductID);
            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                _cartItems.Add(item);
            }
            OnCartChanged();
        }

        public static void RemoveFromCart(int productId)
        {
            _cartItems.RemoveAll(i => i.ProductID == productId);
            OnCartChanged();
        }

        public static void UpdateQuantity(int productId, int quantity)
        {
            var item = _cartItems.FirstOrDefault(i => i.ProductID == productId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    RemoveFromCart(productId);
                }
                else
                {
                    item.Quantity = quantity;
                    OnCartChanged();
                }
            }
        }

        public static void ClearCart()
        {
            _cartItems.Clear();
            OnCartChanged();
        }

        public static decimal GetTotalAmount()
        {
            return _cartItems.Sum(item => item.TotalPrice);
        }

        public static int GetTotalItems()
        {
            return _cartItems.Sum(item => item.Quantity);
        }

        private static void OnCartChanged()
        {
            CartChanged?.Invoke();
        }
    }
}
