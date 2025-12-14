using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Shop
{
    /// <summary>
    /// Shop home page - displays featured products.
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly ProductBLL _productBll = new ProductBLL();
        private readonly ReportsBLL _reportsBll = new ReportsBLL();

        public DataTable? FeaturedProducts { get; set; }
        public DataTable? TopProducts { get; set; }

        public void OnGet()
        {
            // Get all products (limit to first 8 for featured)
            var allProducts = _productBll.GetProductsFiltered(inStockOnly: true);
            FeaturedProducts = allProducts;

            // Get top selling products
            TopProducts = _reportsBll.GetTopSellingProducts(4);
        }
    }
}
