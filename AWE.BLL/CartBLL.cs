using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using AWE.DAL;

namespace AWE.BLL
{
    /// <summary>
    /// Business Logic Layer for Shopping Cart management.
    /// FR-03: Cart Management
    /// </summary>
    public class CartBLL
    {
        private readonly CartDAL _cartDal = new CartDAL();
        private readonly ProductDAL _productDal = new ProductDAL();

        /// <summary>
        /// Gets all cart items for a customer.
        /// </summary>
        public DataTable GetCartItems(int customerId) => _cartDal.GetCartItems(customerId);

        /// <summary>
        /// Adds a product to the cart with validation.
        /// FR-03: Add Product to Cart
        /// </summary>
        public (bool Success, string? Message) AddToCart(int customerId, int productId, int quantity)
        {
            if (customerId <= 0)
                return (false, "Please login to add products to cart.");

            if (quantity <= 0)
                return (false, "Quantity must be greater than 0.");

            // Check product exists and has stock
            var product = _productDal.GetProductById(productId);
            if (product == null)
                return (false, "Product does not exist.");

            int stockQty = Convert.ToInt32(product["Quantity"]);
            if (stockQty <= 0)
                return (false, "Product is out of stock.");

            // Check if adding would exceed stock
            var cartItems = _cartDal.GetCartItems(customerId);
            int currentCartQty = 0;
            foreach (DataRow row in cartItems.Rows)
            {
                if (Convert.ToInt32(row["ProductId"]) == productId)
                {
                    currentCartQty = Convert.ToInt32(row["Quantity"]);
                    break;
                }
            }

            if (currentCartQty + quantity > stockQty)
                return (false, $"Insufficient stock. Only {stockQty} available.");

            bool success = _cartDal.AddToCart(customerId, productId, quantity);
            
            if (success)
                return (true, "Product added to cart.");
            else
                return (false, "Failed to add product to cart.");
        }

        /// <summary>
        /// Updates cart item quantity.
        /// </summary>
        public (bool Success, string Message) UpdateCartItem(int customerId, int productId, int quantity)
        {
            if (quantity <= 0)
                return RemoveFromCart(customerId, productId);

            // Check stock
            var product = _productDal.GetProductById(productId);
            if (product == null)
                return (false, "Product does not exist.");

            int stockQty = Convert.ToInt32(product["Quantity"]);
            if (quantity > stockQty)
                return (false, $"Insufficient stock. Only {stockQty} available.");

            bool success = _cartDal.UpdateCartItemQuantity(customerId, productId, quantity);
            
            if (success)
                return (true, "Cart updated.");
            else
                return (false, "Failed to update cart.");
        }

        /// <summary>
        /// Updates cart item quantity (alias for UpdateCartItem).
        /// </summary>
        public void UpdateCartQuantity(int customerId, int productId, int quantity)
        {
            UpdateCartItem(customerId, productId, quantity);
        }

        /// <summary>
        /// Removes an item from the cart.
        /// </summary>
        public (bool Success, string Message) RemoveFromCart(int customerId, int productId)
        {
            bool success = _cartDal.RemoveFromCart(customerId, productId);
            
            if (success)
                return (true, "Product removed from cart.");
            else
                return (false, "Failed to remove product.");
        }

        /// <summary>
        /// Clears the cart.
        /// </summary>
        public bool ClearCart(int customerId) => _cartDal.ClearCart(customerId);

        /// <summary>
        /// Gets cart item count.
        /// </summary>
        public int GetCartItemCount(int customerId) => _cartDal.GetCartItemCount(customerId);

        /// <summary>
        /// Gets cart total.
        /// </summary>
        public decimal GetCartTotal(int customerId) => _cartDal.GetCartTotal(customerId);

        /// <summary>
        /// Validates cart before checkout.
        /// FR-04: Validate Stock Availability
        /// </summary>
        public (bool IsValid, string Message, List<string> Errors) ValidateCartForCheckout(int customerId)
        {
            var errors = new List<string>();
            var cartItems = _cartDal.GetCartItems(customerId);

            if (cartItems.Rows.Count == 0)
                return (false, "Cart is empty.", errors);

            foreach (DataRow row in cartItems.Rows)
            {
                int productId = Convert.ToInt32(row["ProductId"]);
                string? productName = row["ProductName"]?.ToString();
                int cartQty = Convert.ToInt32(row["Quantity"]);
                int stockQty = Convert.ToInt32(row["StockQuantity"]);

                if (stockQty <= 0)
                {
                    errors.Add($"{productName} is out of stock.");
                }
                else if (cartQty > stockQty)
                {
                    errors.Add($"{productName} only has {stockQty} in stock.");
                }
            }

            if (errors.Count > 0)
                return (false, "Some products are unavailable.", errors);

            return (true, "Cart is valid.", errors);
        }

        #region Async Methods for Web Performance

        /// <summary>
        /// Asynchronously gets all cart items for a customer.
        /// </summary>
        public Task<DataTable> GetCartItemsAsync(int customerId) => _cartDal.GetCartItemsAsync(customerId);

        /// <summary>
        /// Asynchronously adds a product to the cart with validation.
        /// </summary>
        public async Task<(bool Success, string? Message)> AddToCartAsync(int customerId, int productId, int quantity)
        {
            if (customerId <= 0)
                return (false, "Please login to add products to cart.");

            if (quantity <= 0)
                return (false, "Quantity must be greater than 0.");

            var product = await _productDal.GetProductByIdAsync(productId);
            if (product == null)
                return (false, "Product does not exist.");

            int stockQty = Convert.ToInt32(product["Quantity"]);
            if (stockQty <= 0)
                return (false, "Product is out of stock.");

            var cartItems = await _cartDal.GetCartItemsAsync(customerId);
            int currentCartQty = 0;
            foreach (DataRow row in cartItems.Rows)
            {
                if (Convert.ToInt32(row["ProductId"]) == productId)
                {
                    currentCartQty = Convert.ToInt32(row["Quantity"]);
                    break;
                }
            }

            if (currentCartQty + quantity > stockQty)
                return (false, $"Insufficient stock. Only {stockQty} available.");

            bool success = await _cartDal.AddToCartAsync(customerId, productId, quantity);
            
            if (success)
                return (true, "Product added to cart.");
            else
                return (false, "Failed to add product to cart.");
        }

        /// <summary>
        /// Asynchronously updates cart item quantity.
        /// </summary>
        public async Task<(bool Success, string Message)> UpdateCartItemAsync(int customerId, int productId, int quantity)
        {
            if (quantity <= 0)
                return await RemoveFromCartAsync(customerId, productId);

            var product = await _productDal.GetProductByIdAsync(productId);
            if (product == null)
                return (false, "Product does not exist.");

            int stockQty = Convert.ToInt32(product["Quantity"]);
            if (quantity > stockQty)
                return (false, $"Insufficient stock. Only {stockQty} available.");

            bool success = await _cartDal.UpdateCartItemQuantityAsync(customerId, productId, quantity);
            
            if (success)
                return (true, "Cart updated.");
            else
                return (false, "Failed to update cart.");
        }

        /// <summary>
        /// Asynchronously removes an item from the cart.
        /// </summary>
        public async Task<(bool Success, string Message)> RemoveFromCartAsync(int customerId, int productId)
        {
            bool success = await _cartDal.RemoveFromCartAsync(customerId, productId);
            
            if (success)
                return (true, "Product removed from cart.");
            else
                return (false, "Failed to remove product.");
        }

        /// <summary>
        /// Asynchronously clears the cart.
        /// </summary>
        public Task<bool> ClearCartAsync(int customerId) => _cartDal.ClearCartAsync(customerId);

        /// <summary>
        /// Asynchronously gets cart item count.
        /// </summary>
        public Task<int> GetCartItemCountAsync(int customerId) => _cartDal.GetCartItemCountAsync(customerId);

        /// <summary>
        /// Asynchronously gets cart total.
        /// </summary>
        public Task<decimal> GetCartTotalAsync(int customerId) => _cartDal.GetCartTotalAsync(customerId);

        /// <summary>
        /// Asynchronously validates cart before checkout.
        /// </summary>
        public async Task<(bool IsValid, string Message, List<string> Errors)> ValidateCartForCheckoutAsync(int customerId)
        {
            var errors = new List<string>();
            var cartItems = await _cartDal.GetCartItemsAsync(customerId);

            if (cartItems.Rows.Count == 0)
                return (false, "Cart is empty.", errors);

            foreach (DataRow row in cartItems.Rows)
            {
                int productId = Convert.ToInt32(row["ProductId"]);
                string? productName = row["ProductName"]?.ToString();
                int cartQty = Convert.ToInt32(row["Quantity"]);
                int stockQty = Convert.ToInt32(row["StockQuantity"]);

                if (stockQty <= 0)
                {
                    errors.Add($"{productName} is out of stock.");
                }
                else if (cartQty > stockQty)
                {
                    errors.Add($"{productName} only has {stockQty} in stock.");
                }
            }

            if (errors.Count > 0)
                return (false, "Some products are unavailable.", errors);

            return (true, "Cart is valid.", errors);
        }

        #endregion
    }
}
