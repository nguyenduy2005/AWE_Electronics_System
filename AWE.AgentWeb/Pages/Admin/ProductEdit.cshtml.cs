using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using AWE.AgentWeb.Services;
using System.Data;

namespace AWE.AgentWeb.Pages.Admin
{
    [Authorize(Roles = "Agent")]
    public class ProductEditModel : PageModel
    {
        private readonly ProductBLL _productBll = new ProductBLL();
        private readonly ImageUploadService _imageService;

        public ProductEditModel(ImageUploadService imageService)
        {
            _imageService = imageService;
        }

        [BindProperty]
        public int Id { get; set; }
        
        [BindProperty]
        public string Name { get; set; } = string.Empty;
        
        [BindProperty]
        public decimal Price { get; set; }
        
        [BindProperty]
        public int Quantity { get; set; }
        
        [BindProperty]
        public string? ImageUrl { get; set; }
        
        [BindProperty]
        public IFormFile? ImageFile { get; set; }
        
        [BindProperty]
        public bool RemoveImage { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet(int? id)
        {
            if (id.HasValue && id > 0)
            {
                DataRow? row = _productBll.GetProductById(id.Value);
                if (row != null)
                {
                    Id = Convert.ToInt32(row["Id"]);
                    Name = row["Name"]?.ToString() ?? string.Empty;
                    Price = Convert.ToDecimal(row["Price"]);
                    Quantity = Convert.ToInt32(row["Quantity"]);
                    ImageUrl = row["ImageUrl"] != DBNull.Value ? row["ImageUrl"]?.ToString() : null;
                }
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                ErrorMessage = "Product name is required.";
                return Page();
            }
            if (Price < 0)
            {
                ErrorMessage = "Invalid price.";
                return Page();
            }
            if (Quantity < 0)
            {
                ErrorMessage = "Invalid quantity.";
                return Page();
            }

            string? newImageUrl = ImageUrl;
            
            if (RemoveImage)
            {
                _imageService.DeleteImage(ImageUrl);
                newImageUrl = null;
            }
            else if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadResult = await _imageService.UploadImageAsync(ImageFile);
                if (!uploadResult.Success)
                {
                    ErrorMessage = uploadResult.ErrorMessage ?? "Image upload error.";
                    return Page();
                }
                
                if (!string.IsNullOrEmpty(ImageUrl) && !string.IsNullOrEmpty(uploadResult.ImageUrl))
                {
                    _imageService.DeleteImage(ImageUrl);
                }
                
                newImageUrl = uploadResult.ImageUrl;
            }

            bool ok;
            if (Id > 0)
            {
                ok = _productBll.UpdateProduct(Id, Name, Price, Quantity, newImageUrl);
                TempData["Message"] = ok ? "Product updated successfully!" : "Failed to update product.";
            }
            else
            {
                ok = _productBll.AddProduct(Name, Price, Quantity, newImageUrl);
                TempData["Message"] = ok ? "Product added successfully!" : "Failed to add product.";
            }
            TempData["IsSuccess"] = ok;

            if (ok) return RedirectToPage("/Admin/Products");
            ErrorMessage = "An error occurred. Please try again.";
            return Page();
        }
    }
}
