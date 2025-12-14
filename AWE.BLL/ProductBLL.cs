using System.Data;
using AWE.DAL;

namespace AWE.BLL
{
    /// <summary>
    /// Business Logic Layer for Product management.
    /// Handles product CRUD operations and validation.
    /// </summary>
    public class ProductBLL
    {
        private readonly ProductDAL _dal = new ProductDAL();

        /// <summary>
        /// Retrieves all products from the database.
        /// </summary>
        public DataTable GetAllProducts()
        {
            return _dal.GetAllProducts();
        }

        public DataRow? GetProductById(int id)
        {
            return _dal.GetProductById(id);
        }

        /// <summary>
        /// Searches products by keyword.
        /// </summary>
        public DataTable GetProductsBySearch(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllProducts();
            return _dal.GetProductsBySearch(keyword);
        }

        /// <summary>
        /// Gets products with optional filtering.
        /// </summary>
        public DataTable GetProductsFiltered(string? keyword = null, decimal? minPrice = null,
            decimal? maxPrice = null, bool? inStockOnly = null)
        {
            return _dal.GetProductsFiltered(keyword, minPrice, maxPrice, inStockOnly);
        }

        /// <summary>
        /// Gets products with optional filtering and server-side pagination.
        /// More efficient for large datasets.
        /// </summary>
        public (DataTable Products, int TotalCount) GetProductsFilteredPaged(
            string? keyword = null, decimal? minPrice = null,
            decimal? maxPrice = null, bool? inStockOnly = null,
            int page = 1, int pageSize = 12, string? sortColumn = null, bool sortAsc = true)
        {
            return _dal.GetProductsFilteredPaged(keyword, minPrice, maxPrice, inStockOnly, 
                page, pageSize, sortColumn, sortAsc);
        }

        /// <summary>
        /// Inserts a new product into the database.
        /// </summary>
        public bool InsertProduct(string name, decimal price, int qty, string? imageUrl = null)
        {
            return _dal.InsertProduct(name, price, qty, imageUrl);
        }

        /// <summary>
        /// Adds a new product (alias for InsertProduct with validation).
        /// </summary>
        public bool AddProduct(string name, decimal price, int qty, string? imageUrl = null)
        {
            if (string.IsNullOrWhiteSpace(name) || price <= 0 || qty < 0)
                return false;
            return _dal.InsertProduct(name, price, qty, imageUrl);
        }

        /// <summary>
        /// Updates an existing product's information.
        /// </summary>
        public bool UpdateProduct(int id, string name, decimal price, int qty, string? imageUrl = null)
        {
            return _dal.UpdateProduct(id, name, price, qty, imageUrl);
        }

        /// <summary>
        /// Updates only the quantity of a product.
        /// </summary>
        public bool UpdateProductQuantity(int id, int quantity)
        {
            return _dal.UpdateProductQuantity(id, quantity);
        }

        /// <summary>
        /// Updates only the image of a product.
        /// </summary>
        public bool UpdateProductImage(int id, string? imageUrl)
        {
            return _dal.UpdateProductImage(id, imageUrl);
        }

        /// <summary>
        /// Deletes a product from the database.
        /// </summary>
        public bool DeleteProduct(int id)
        {
            return _dal.DeleteProduct(id);
        }

        /// <summary>
        /// Validates and adds a new product with business rule checks.
        /// </summary>
        public string AddNewProduct(string name, decimal price, int stock, string? imageUrl = null)
        {
            if (string.IsNullOrWhiteSpace(name) || price <= 0 || stock < 0)
            {
                return "Error: Invalid product data (Name required, Price > 0, Stock >= 0).";
            }

            bool ok = _dal.InsertProduct(name, price, stock, imageUrl);
            return ok ? "Success: Product added to inventory." : "Error: Failed to save to database.";
        }

        /// <summary>
        /// Validates product name for business rules.
        /// </summary>
        public bool ValidateProductName(string name)
        {
            return !string.IsNullOrWhiteSpace(name);
        }

        /// <summary>
        /// Validates product price.
        /// </summary>
        public bool ValidatePrice(decimal price)
        {
            return price > 0 && price <= 999999.99m;
        }

        /// <summary>
        /// Validates stock quantity.
        /// </summary>
        public bool ValidateQuantity(int quantity)
        {
            return quantity >= 0 && quantity <= 100000;
        }

        /// <summary>
        /// Validates image URL.
        /// </summary>
        public bool ValidateImageUrl(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return true; // Image is optional
            
            // Check if it's a valid URL or relative path
            if (imageUrl.StartsWith("/") || imageUrl.StartsWith("http://") || imageUrl.StartsWith("https://"))
                return true;
            
            return false;
        }

        /// <summary>
        /// Calculates discount based on quantity.
        /// </summary>
        public decimal CalculateTotalWithDiscount(int quantity, decimal unitPrice)
        {
            decimal total = quantity * unitPrice;
            
            if (quantity >= 100)
            {
                total *= 0.9m; // 10% discount
            }
            else if (quantity >= 50)
            {
                total *= 0.95m; // 5% discount
            }

            return total;
        }

        #region Async Methods for Web Performance

/// <summary>
/// Asynchronously retrieves all products.
/// </summary>
public Task<DataTable> GetAllProductsAsync()
{
    return _dal.GetAllProductsAsync();
}

/// <summary>
/// Asynchronously retrieves a product by ID.
/// </summary>
public Task<DataRow?> GetProductByIdAsync(int id)
{
    return _dal.GetProductByIdAsync(id);
}

/// <summary>
/// Asynchronously gets products with filtering and server-side pagination.
/// </summary>
public Task<(DataTable Products, int TotalCount)> GetProductsFilteredPagedAsync(
    string? keyword = null, decimal? minPrice = null,
    decimal? maxPrice = null, bool? inStockOnly = null,
    int page = 1, int pageSize = 12, string? sortColumn = null, bool sortAsc = true)
{
    return _dal.GetProductsFilteredPagedAsync(keyword, minPrice, maxPrice, inStockOnly, 
        page, pageSize, sortColumn, sortAsc);
}

#endregion
    }
}
