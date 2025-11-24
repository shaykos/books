
using Books.DAL;

namespace Books.BL
{
    public class Book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public int AuthorID { get; set; }
        public string AuthorName { get; set; }

        internal static int AddBook(Book book)
        {
            BookDAL _bookDAL = new BookDAL();
            return _bookDAL.AddBook(book);
        }

        internal static List<Book> GetAllBooks()
        {
            BookDAL _bookDAL = new BookDAL();
            return _bookDAL.GetAllBooks();
        }
    }
}
