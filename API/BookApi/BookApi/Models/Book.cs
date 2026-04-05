using System.Text.Json.Serialization;

namespace BookApi.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public bool IsAvailable { get; set; }

        public int CategoryId { get; set; }
  
        public Category? Category { get; set; }
    }
}
