using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System.IO;

namespace GestionProduits.Services
{
    public interface IImageService
    {
        Task<string> SaveImageAsync(IFormFile imageFile, string uploadPath, int maxWidth = 800, int maxHeight = 600);
        void DeleteImage(string imageFileName, string uploadPath);
        Task<string> ResizeImageAsync(Stream imageStream, string fileName, string uploadPath, int maxWidth, int maxHeight);
    }

    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ImageService> _logger;

        public ImageService(IWebHostEnvironment environment, ILogger<ImageService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public async Task<string> SaveImageAsync(IFormFile imageFile, string uploadPath, int maxWidth = 800, int maxHeight = 600)
        {
            try
            {
                if (imageFile == null || imageFile.Length == 0)
                    return string.Empty;

                // Créer le dossier s'il n'existe pas
                var fullPath = Path.Combine(_environment.WebRootPath, uploadPath);
                if (!Directory.Exists(fullPath))
                    Directory.CreateDirectory(fullPath);

                // Générer un nom de fichier unique
                var uniqueFileName = Guid.NewGuid().ToString() + "_" +
                    Path.GetFileName(imageFile.FileName)
                        .Replace(" ", "_")
                        .Replace("(", "")
                        .Replace(")", "");

                // Redimensionner et sauvegarder l'image
                return await ResizeImageAsync(imageFile.OpenReadStream(), uniqueFileName, uploadPath, maxWidth, maxHeight);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la sauvegarde de l'image");
                return string.Empty;
            }
        }

        public async Task<string> ResizeImageAsync(Stream imageStream, string fileName, string uploadPath, int maxWidth, int maxHeight)
        {
            try
            {
                var fullPath = Path.Combine(_environment.WebRootPath, uploadPath, fileName);

                using (var image = await Image.LoadAsync(imageStream))
                {
                    // Calculer les nouvelles dimensions en conservant le ratio
                    var ratioX = (double)maxWidth / image.Width;
                    var ratioY = (double)maxHeight / image.Height;
                    var ratio = Math.Min(ratioX, ratioY);

                    var newWidth = (int)(image.Width * ratio);
                    var newHeight = (int)(image.Height * ratio);

                    // Redimensionner l'image
                    image.Mutate(x => x.Resize(newWidth, newHeight));

                    // Sauvegarder l'image redimensionnée
                    await image.SaveAsync(fullPath);
                }

                return fileName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du redimensionnement de l'image");
                return string.Empty;
            }
        }

        public void DeleteImage(string imageFileName, string uploadPath)
        {
            try
            {
                if (!string.IsNullOrEmpty(imageFileName))
                {
                    var fullPath = Path.Combine(_environment.WebRootPath, uploadPath, imageFileName);
                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la suppression de l'image");
            }
        }
    }
}