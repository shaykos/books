
using Books.DAL;

namespace Books.BL
{
    public class Author
    {
        public int AuthorID { get; set; }
        public string AuthorName { get; set; }
        public List<Book> books { get; set; }

        internal static List<Author> GetAllAuthors()
        {
            AuthorDAL _authorDAL = new AuthorDAL();
            return _authorDAL.GetAllAutors();
        }
    }
}
