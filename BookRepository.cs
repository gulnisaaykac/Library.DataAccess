
using Library.DataAccess.Models;
using Microsoft.Data.SqlClient;

namespace Library.DataAccess;

public class BookRepository
{
    private readonly DataBase _db;

    public BookRepository(DataBase db)
    {
        _db = db;
    }

    public List<Book> GetBooks()
    {
        var books = new List<Book>();

        using var reader = _db.ExecuteReader("sp_GetBooks");
        while (reader.Read())
        {
            var cityOrdinal = reader.GetOrdinal("City");

            books.Add(new Book
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Author = reader.GetString(reader.GetOrdinal("Author")),
                Category = reader.GetString(reader.GetOrdinal("Category")),
                City = reader.IsDBNull(cityOrdinal)
                    ? ""
                    : reader.GetString(cityOrdinal),
            });
        }

        return books;
    }

    public int InsertBook(Book book)
    {
        var newId = _db.ExecuteScalar(
            "sp_InsertBook",
            new SqlParameter("@Title", book.Title),
            new SqlParameter("@Author", book.Author),
            new SqlParameter("@Category", book.Category),
            new SqlParameter("@City", book.City)
        );

        return Convert.ToInt32(newId);
    }

    public void DeleteBook(int id)
    {
        _db.ExecuteNonQuery(
            "sp_DeleteBook",
            new SqlParameter("@Id", id)
        );
    }

    public void UpdateBook(Book book)
    {
        _db.ExecuteNonQuery(
            "sp_UpdateBook",
            new SqlParameter("@Id", book.Id),
            new SqlParameter("@Title", book.Title),
            new SqlParameter("@Author", book.Author),
            new SqlParameter("@Category", book.Category),
            new SqlParameter("@City", book.City)
        );
    }
}