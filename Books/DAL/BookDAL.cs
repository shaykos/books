using Books.BL;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Books.DAL
{
    public class BookDAL : DBServices
    {
        private SqlDataReader reader;
        private SqlConnection connection;
        private SqlCommand command;

        public List<Book> GetAllBooks()
        {
            try
            {
                connection = Connect("DefaultConnection");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            command = CreateCommandWithStoredProcedure("GetAllBooks", connection, null);

            try
            {
                List<Book> lst = new List<Book>();
                reader = command.ExecuteReader(CommandBehavior.CloseConnection);
                while (reader.Read())
                {
                    lst.Add(new Book
                    {
                        BookID = Convert.ToInt32(reader["BookID"].ToString()),
                        Title = reader["Title"].ToString(),
                        AuthorID = reader["AuthorID"].ToString() == "" ? -1 : Convert.ToInt32(reader["AuthorID"].ToString()),
                        AuthorName = reader["AuthorName"].ToString()
                    });
                }
                return lst;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (connection != null)
                    connection.Close();
            }
        }

        public int AddBook(Book book)
        {
            try
            {
                connection = Connect("DefaultConnection");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            Dictionary<string, object> paramDic = new Dictionary<string, object>();
            paramDic.Add("@Title", book.Title);
            paramDic.Add("@AuthorID", book.AuthorID);

            command = CreateCommandWithStoredProcedure("AddBook", connection, paramDic);

            try
            {
                reader = command.ExecuteReader(CommandBehavior.CloseConnection);
                if (reader.Read())
                    return Convert.ToInt32(reader["NewBookID"].ToString());
                else return -1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (connection != null)
                    connection.Close();
            }
        }

    }
}
