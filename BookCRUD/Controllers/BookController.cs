using Microsoft.AspNetCore.Mvc;
using BookCRUD.Data;
using BookCRUD.Models;

namespace BookCRUD.Controllers
{	
	public class BookController : Controller
	{
		private readonly BookDbContext IBook;

		public BookController(BookDbContext IBook)
		{
			this.IBook = IBook;
		}

		public IActionResult Index()
		{
			var bookData = IBook.Books.ToList();
			return View(bookData);
		}

		public IActionResult Create()
		{
  			return View();
		}

		[HttpPost]
		public IActionResult Create(Book book)
		{
			IBook.Books.Add(book);
			IBook.SaveChanges();
			return RedirectToAction("Index");
		}

		public IActionResult Details(int Id) 
		{
			var bookDetail = IBook.Books.FirstOrDefault(s => s.Id == Id);
			return View(bookDetail);
		}

		public IActionResult Edit(int Id)
		{
			var bookDetail = IBook.Books.FirstOrDefault(s => s.Id == Id);
			return View(bookDetail);
		}

		[HttpPost]
		public IActionResult Edit(Book book)
		{
			IBook.Books.Update(book);
			IBook.SaveChanges();
			return RedirectToAction("Index");
		}

		public IActionResult Delete(int Id)
		{
			var bookDetail = IBook.Books.FirstOrDefault(s => s.Id == Id);
			return View(bookDetail);
		}

		[HttpPost]
		public IActionResult Delete(Book book) 
		{
			IBook.Books.Remove(book);
			IBook.SaveChanges();
			return RedirectToAction("Index");
		}
	}
}
