using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Admin
{
    [Authorize(Roles = "Agent")]
    public class SeedImagesModel : PageModel
    {
        private readonly ProductBLL _productBll = new ProductBLL();

        public DataTable? AllProducts { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }
        public int WithImagesCount { get; set; }
        public int NoImagesCount { get; set; }

        public void OnGet()
        {
            LoadProductsAndStats();
        }

        private void LoadProductsAndStats()
        {
            AllProducts = _productBll.GetAllProducts();
            WithImagesCount = 0;
            NoImagesCount = 0;

            if (AllProducts != null)
            {
                foreach (DataRow row in AllProducts.Rows)
                {
                    string? imageUrl = row["ImageUrl"] != DBNull.Value ? row["ImageUrl"]?.ToString() : null;
                    if (string.IsNullOrEmpty(imageUrl))
                        NoImagesCount++;
                    else
                        WithImagesCount++;
                }
            }
        }

        /// <summary>
        /// Clear ALL images
        /// </summary>
        public IActionResult OnPostClearAll()
        {
            AllProducts = _productBll.GetAllProducts();
            int count = 0;

            if (AllProducts != null)
            {
                foreach (DataRow row in AllProducts.Rows)
                {
                    int id = Convert.ToInt32(row["Id"]);
                    string? currentImage = row["ImageUrl"] != DBNull.Value ? row["ImageUrl"]?.ToString() : null;
                    
                    if (!string.IsNullOrEmpty(currentImage))
                    {
                        if (_productBll.UpdateProductImage(id, null))
                        {
                            count++;
                        }
                    }
                }
            }

            Message = $"Cleared images from {count} products.";
            IsSuccess = true;
            
            LoadProductsAndStats();
            return Page();
        }
    }
}
