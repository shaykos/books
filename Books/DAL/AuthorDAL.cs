using Books.BL;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Books.DAL
{
    public class AuthorDAL: DBServices
    {
        private SqlDataReader reader;
        private SqlConnection connection;
        private SqlCommand command;

        public List<Author> GetAllAutors()
        {
            try
            {
                connection = Connect("DefaultConnection");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            command = CreateCommandWithStoredProcedure("GetAllAuthors", connection, null);

            try
            {
                List<Author> lst = new List<Author>();
                reader = command.ExecuteReader(CommandBehavior.CloseConnection);
                while (reader.Read())
                {
                    lst.Add(new Author
                    {
                        AuthorID = Convert.ToInt32(reader["AuthorID"].ToString()),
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
    }
}
