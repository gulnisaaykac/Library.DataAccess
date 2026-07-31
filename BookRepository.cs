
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
                Summary= reader.IsDBNull(reader.GetOrdinal("Summary"))
                    ? ""
                    : reader.GetString(reader.GetOrdinal("Summary")),
                CoverUrl = reader.IsDBNull(reader.GetOrdinal("CoverUrl"))
                    ? ""
                    : reader.GetString(reader.GetOrdinal("CoverUrl")),

            });
        }

        return books;
    }
    public Book? GetBookById(int id)
    {
        using var reader = _db.ExecuteReader(
            "sp_GetBookById",
            new SqlParameter("@Id", id)
        );

        if (!reader.Read())
            return null;

        return new Book
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Title = reader.GetString(reader.GetOrdinal("Title")),
            Author = reader.GetString(reader.GetOrdinal("Author")),
            Category = reader.GetString(reader.GetOrdinal("Category")),
            City = reader.IsDBNull(reader.GetOrdinal("City"))
                ? ""
                : reader.GetString(reader.GetOrdinal("City")),
            Summary = reader.IsDBNull(reader.GetOrdinal("Summary"))
                ? ""
                : reader.GetString(reader.GetOrdinal("Summary")),
            CoverUrl = reader.IsDBNull(reader.GetOrdinal("CoverUrl"))
                ? ""
                : reader.GetString(reader.GetOrdinal("CoverUrl")),
        };
    }

    public int InsertBook(Book book)
    {
        var newId = _db.ExecuteScalar(
            "sp_InsertBook",
            new SqlParameter("@Title", book.Title),
            new SqlParameter("@Author", book.Author),
            new SqlParameter("@Category", book.Category),
            new SqlParameter("@City", book.City),
            new SqlParameter("@Summary", (object?)book.Summary ?? DBNull.Value),
            new SqlParameter("@CoverUrl", (object?)book.CoverUrl ?? DBNull.Value)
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