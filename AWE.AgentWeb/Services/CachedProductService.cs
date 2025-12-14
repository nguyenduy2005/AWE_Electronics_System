using Microsoft.Extensions.Caching.Memory;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Services
{
    /// <summary>
    /// Provides cached access to product data for improved performance.
    /// </summary>
    public class CachedProductService
    {
        private readonly IMemoryCache _cache;
        private readonly ProductBLL _productBll;
        private readonly ReportsBLL _reportsBll;

        private static readonly TimeSpan DefaultCacheDuration = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan ShortCacheDuration = TimeSpan.FromMinutes(1);

        // Cache keys
        private const string AllProductsCacheKey = "AllProducts";
        private const string LowStockProductsCacheKey = "LowStockProducts";
        private const string TopSellingProductsCacheKey = "TopSellingProducts";
        private const string BasicStatsCacheKey = "BasicStatistics";

        public CachedProductService(IMemoryCache cache)
        {
            _cache = cache;
            _productBll = new ProductBLL();
            _reportsBll = new ReportsBLL();
        }

        /// <summary>
        /// Gets all products with caching.
        /// </summary>
        public DataTable GetAllProducts()
        {
            return _cache.GetOrCreate(AllProductsCacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = DefaultCacheDuration;
                entry.Priority = CacheItemPriority.High;
                return _productBll.GetAllProducts();
            })!;
        }

        /// <summary>
        /// Gets low stock products with caching.
        /// </summary>
        public DataTable GetLowStockProducts(int threshold = 10)
        {
            var cacheKey = $"{LowStockProductsCacheKey}_{threshold}";
            return _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = ShortCacheDuration;
                return _reportsBll.GetLowStockProducts(threshold);
            })!;
        }

        /// <summary>
        /// Gets top selling products with caching.
        /// </summary>
        public DataTable GetTopSellingProducts(int topN = 5)
        {
            var cacheKey = $"{TopSellingProductsCacheKey}_{topN}";
            return _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = DefaultCacheDuration;
                return _reportsBll.GetTopSellingProducts(topN);
            })!;
        }

        /// <summary>
        /// Gets basic statistics with caching.
        /// </summary>
        public DataTable GetBasicStatistics()
        {
            return _cache.GetOrCreate(BasicStatsCacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = ShortCacheDuration;
                return _reportsBll.GetBasicStatistics();
            })!;
        }

        /// <summary>
        /// Invalidates product-related caches when data changes.
        /// Call this after product create/update/delete operations.
        /// </summary>
        public void InvalidateProductCache()
        {
            _cache.Remove(AllProductsCacheKey);
            _cache.Remove(BasicStatsCacheKey);
            
            // Remove low stock caches (all thresholds)
            for (int i = 1; i <= 100; i++)
            {
                _cache.Remove($"{LowStockProductsCacheKey}_{i}");
            }
        }

        /// <summary>
        /// Invalidates order-related caches when orders change.
        /// </summary>
        public void InvalidateOrderCache()
        {
            _cache.Remove(BasicStatsCacheKey);
            
            // Remove top selling caches
            for (int i = 1; i <= 20; i++)
            {
                _cache.Remove($"{TopSellingProductsCacheKey}_{i}");
            }
        }
    }
}
