using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _env;

        private const string UploadsFolder = "uploads";
        private const string CoversFolder = "covers";
        private const string AttachmentsFolder = "attachments";

        public HomeController(IWebHostEnvironment env)
        {
            _env = env;
        }

        public IActionResult Index()
        {
            if (TempData["CurrentDate"] == null)
            {
                TempData["CurrentDate"] = DateTime.Today.ToString("D");
            }

            ViewBag.ActivePage = "Home";
            return View();
        }

        public IActionResult Privacy()
        {
            ViewBag.ActivePage = "Home";
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }


        private string? SaveCoverImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var relativePath = Path.Combine(UploadsFolder, CoversFolder, fileName);
            var fullPath = Path.Combine(_env.WebRootPath ?? "wwwroot", relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return "/" + relativePath.Replace("\\", "/");
        }

        private string? SaveAttachment(IFormFile file, int bookId)
        {
            if (file == null || file.Length == 0)
                return null;

            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var relativePath = Path.Combine(UploadsFolder, AttachmentsFolder, bookId.ToString(), fileName);
            var fullPath = Path.Combine(_env.WebRootPath ?? "wwwroot", relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return "/" + relativePath.Replace("\\", "/");
        }

        private List<string> SaveAttachments(IEnumerable<IFormFile> files, int bookId)
        {
            var paths = new List<string>();

            if (files == null)
                return paths;

            foreach (var file in files)
            {
                var path = SaveAttachment(file, bookId);
                if (path != null)
                    paths.Add(path);
            }

            return paths;
        }

        private void DeleteFile(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
                return;

            var path = relativePath.TrimStart('/');
            var fullPath = Path.Combine(_env.WebRootPath ?? "wwwroot", path);

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }

        private void DeleteAttachmentFiles(IEnumerable<string> relativePaths)
        {
            foreach (var path in relativePaths ?? Enumerable.Empty<string>())
            {
                DeleteFile(path);
            }
        }

       

        [HttpPost]
        public IActionResult Upload(IFormFile cover, List<IFormFile> attachments)
        {
            var coverPath = SaveCoverImage(cover);
            var attachmentPaths = SaveAttachments(attachments, 1);

            return Ok(new
            {
                Cover = coverPath,
                Attachments = attachmentPaths
            });
        }
    }
}
