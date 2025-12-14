namespace AWE.AgentWeb.Services
{
    /// <summary>
    /// Service to handle product image uploads.
    /// </summary>
    public class ImageUploadService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const long MaxFileSize = 5 * 1024 * 1024; // 5MB

        public ImageUploadService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        /// <summary>
        /// Uploads an image and returns the relative URL.
        /// </summary>
        public async Task<(bool Success, string? ImageUrl, string? ErrorMessage)> UploadImageAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0)
            {
                return (true, null, null); // No file is OK (image is optional)
            }

            // Validate file size
            if (file.Length > MaxFileSize)
            {
                return (false, null, "File size too large. Maximum 5MB allowed.");
            }

            // Validate file extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
            {
                return (false, null, "Invalid file format. Allowed: jpg, jpeg, png, gif, webp.");
            }

            // Create upload directory if not exists
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "products");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Generate unique filename
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Save file
            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var imageUrl = $"/uploads/products/{uniqueFileName}";
                return (true, imageUrl, null);
            }
            catch (Exception ex)
            {
                return (false, null, $"Error saving file: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes an image file.
        /// </summary>
        public bool DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl) || !imageUrl.StartsWith("/uploads/"))
            {
                return true; // Nothing to delete
            }

            try
            {
                var filePath = Path.Combine(_environment.WebRootPath, imageUrl.TrimStart('/'));
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
