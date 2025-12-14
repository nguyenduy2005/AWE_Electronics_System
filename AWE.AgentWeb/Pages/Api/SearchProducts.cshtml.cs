using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Api
{
    public class SearchProductsModel : PageModel
    {
        private readonly ProductBLL _productBll = new ProductBLL();

        public IActionResult OnGet(string q)
        {
            if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
            {
                return new JsonResult(new { results = Array.Empty<object>() });
            }

            var products = _productBll.GetProductsFiltered(q, null, null, true);
            
            var results = new List<object>();
            int count = 0;
            
            foreach (DataRow row in products.Rows)
            {
                if (count >= 8) break; // Limit to 8 results
                
                results.Add(new
                {
                    id = row["Id"],
                    name = row["Name"]?.ToString(),
                    price = Convert.ToDecimal(row["Price"]),
                    priceFormatted = string.Format("{0:N0} ð", row["Price"]),
                    quantity = Convert.ToInt32(row["Quantity"])
                });
                count++;
            }

            return new JsonResult(new { results });
        }
    }
}
