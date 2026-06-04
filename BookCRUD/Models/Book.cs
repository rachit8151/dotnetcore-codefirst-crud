using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace BookCRUD.Models
{
	public class Book
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public string Type { get; set; }
	}
}
