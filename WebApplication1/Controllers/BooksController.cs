using LibraryManagementSystem;
using LibraryManagementSystem.Entities;
using LibraryManagementSystem.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authorization;

namespace WebApplication1.Controllers
{
    [Authorize]  // Only logged-in Librarians can manage books
    public class BooksController : Controller
    {
        private readonly BookRepository _bookRepository;
        private readonly LibraryContext _context;
        private readonly IWebHostEnvironment _env;

        public BooksController(BookRepository bookRepository, LibraryContext context, IWebHostEnvironment env)
        {
            _bookRepository = bookRepository;
            _context = context;
            _env = env;
        }

        public IActionResult Index(string searchTerm, int categoryId, decimal minPrice, decimal maxPrice, string sortBy, int pageNumber = 1, int size = 3)
        {
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(b => b.Title.Contains(searchTerm) || b.Author.Name.Contains(searchTerm));
            }

            if (categoryId > 0)
            {
                query = query.Where(b => b.CategoryId == categoryId);
            }

            if (minPrice > 0)
            {
                query = query.Where(b => b.Price >= minPrice);
            }

            if (maxPrice > 0)
            {
                query = query.Where(b => b.Price <= maxPrice);
            }

            if (sortBy == "price")
            {
                query = query.OrderBy(b => b.Price);
            }
            else if (sortBy == "date")
            {
                query = query.OrderByDescending(b => b.PublishYear);
            }
            else
            {
                query = query.OrderBy(b => b.Title); 
            }

            var books = query.Skip((pageNumber - 1) * size).Take(size).ToList();

            List<Category> categories = _context.Categories.ToList();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId);
            
            ViewBag.SearchTerm = searchTerm;
            ViewBag.CategoryId = categoryId;
            ViewBag.SortBy = sortBy;
            ViewBag.PageNumber = pageNumber;
            ViewBag.PageSize = size;

            return View(books);
        }

        public IActionResult Details(int id)
        {
            Book? book = _bookRepository.GetBookWithDetails(id);

            if (book == null) 
            {
                return NotFound();
            }

            return View(book);
        }

        public IActionResult Create()
        {
            ViewBag.Authors = new SelectList(_context.Authors.ToList(), "Id", "Name");
            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Book newBook, IFormFile coverImage, List<IFormFile> attachments)
        {
            if (ModelState.IsValid)
            {
                if (coverImage != null)
                {
                    string uploadsFolder = Path.Combine(_env.WebRootPath, "images", "covers");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + coverImage.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        coverImage.CopyTo(fileStream);
                    }
                    newBook.ImageUrl = "/images/covers/" + uniqueFileName;
                }

                _bookRepository.Add(newBook);

                if (attachments != null && attachments.Count > 0)
                {
                    foreach (var file in attachments)
                    {
                        string attFolder = Path.Combine(_env.WebRootPath, "files", "attachments");
                        if (!Directory.Exists(attFolder)) Directory.CreateDirectory(attFolder);
                        string uniqueName = Guid.NewGuid().ToString() + "_" + file.FileName;
                        string fp = Path.Combine(attFolder, uniqueName);
                        using (var fs = new FileStream(fp, FileMode.Create))
                        {
                            file.CopyTo(fs);
                        }
                        
                        BookAttachment bookAttachment = new BookAttachment();
                        bookAttachment.BookId = newBook.Id;
                        bookAttachment.FileName = file.FileName;
                        bookAttachment.FilePath = "/files/attachments/" + uniqueName;
                        
                        _context.BookAttachments.Add(bookAttachment);
                    }
                }

                _bookRepository.Save();

                return RedirectToAction("Index");
            }

            ViewBag.Authors = new SelectList(_context.Authors.ToList(), "Id", "Name");
            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "Id", "Name");
            return View(newBook);
        }

        public IActionResult Edit(int id)
        {
            Book? book = _bookRepository.GetById(id);
            
            if (book == null) 
            {
                return NotFound();
            }

            ViewBag.Authors = new SelectList(_context.Authors.ToList(), "Id", "Name", book.AuthorId);
            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "Id", "Name", book.CategoryId);
            
            return View(book);
        }

        [HttpPost]
        public IActionResult Edit(Book updatedBook, IFormFile coverImage)
        {
            if (ModelState.IsValid)
            {
                Book? oldBook = _bookRepository.GetById(updatedBook.Id);
                if (oldBook == null) return NotFound();

                oldBook.Title = updatedBook.Title;
                oldBook.ISBN = updatedBook.ISBN;
                oldBook.PublishYear = updatedBook.PublishYear;
                oldBook.Price = updatedBook.Price;
                oldBook.AuthorId = updatedBook.AuthorId;
                oldBook.CategoryId = updatedBook.CategoryId;
                oldBook.Description = updatedBook.Description;

                if (coverImage != null)
                {
                    string uploadsFolder = Path.Combine(_env.WebRootPath, "images", "covers");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + coverImage.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        coverImage.CopyTo(fileStream);
                    }
                    oldBook.ImageUrl = "/images/covers/" + uniqueFileName;
                }

                _bookRepository.Update(oldBook);
                _bookRepository.Save();

                return RedirectToAction("Index");
            }

            ViewBag.Authors = new SelectList(_context.Authors.ToList(), "Id", "Name", updatedBook.AuthorId);
            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "Id", "Name", updatedBook.CategoryId);
            return View(updatedBook);
        }

        public IActionResult Delete(int id)
        {
            Book? book = _bookRepository.GetBookWithDetails(id);
            
            if (book == null) 
            {
                return NotFound();
            }

            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _bookRepository.Delete(id);
            _bookRepository.Save();
            return RedirectToAction("Index");
        }
    }
}
