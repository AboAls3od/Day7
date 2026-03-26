WebApplication1\FileStorageService.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace WebApplication1
{
    // Plain helper class — not registered in DI, instantiated where needed
    public class FileStorageService
    {
        private readonly IWebHostEnvironment _env;
        private const string UploadsFolder = "uploads";
        private const string CoversFolder = "covers";
        private const string AttachmentsFolder = "attachments";

        public FileStorageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public string? SaveCoverImage(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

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

        public string? SaveAttachment(IFormFile file, int bookId)
        {
            if (file == null || file.Length == 0) return null;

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

        public List<string> SaveAttachments(IEnumerable<IFormFile> files, int bookId)
        {
            var paths = new List<string>();
            if (files == null) return paths;
            foreach (var file in files)
            {
                var path = SaveAttachment(file, bookId);
                if (path != null) paths.Add(path);
            }
            return paths;
        }

        public void DeleteFile(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return;
            var path = relativePath.TrimStart('/');
            var fullPath = Path.Combine(_env.WebRootPath ?? "wwwroot", path);
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        public void DeleteAttachmentFiles(IEnumerable<string> relativePaths)
        {
            foreach (var path in relativePaths ?? Enumerable.Empty<string>())
                DeleteFile(path);
        }
    }
}