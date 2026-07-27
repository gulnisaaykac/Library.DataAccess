using Library.DataAccess.Models;
using Microsoft.Data.SqlClient;

namespace Library.DataAccess;

public class CategoryRepository
{
    private readonly DataBase _db;

    public CategoryRepository(DataBase db)
    {
        _db = db;
    }

    public List<Category> GetCategories()
    {
        var categories = new List<Category>();

        using var reader = _db.ExecuteReader("sp_GetCategories");
        while (reader.Read())
        {
            categories.Add(new Category
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Description = reader.GetString(reader.GetOrdinal("Description")),
            });
        }

        return categories;
    }

    public int InsertCategory(Category category)
    {
        var newId = _db.ExecuteScalar(
            "sp_InsertCategory",
            new SqlParameter("@Name", category.Name),
            new SqlParameter("@Description", category.Description)
        );

        return Convert.ToInt32(newId);
    }

    public void DeleteCategory(int id)
    {
        _db.ExecuteNonQuery(
            "sp_DeleteCategory",
            new SqlParameter("@Id", id)
        );
    }

    public void UpdateCategory(Category category)
    {
        _db.ExecuteNonQuery(
            "sp_UpdateCategory",
            new SqlParameter("@Id", category.Id),
            new SqlParameter("@Name", category.Name),
            new SqlParameter("@Description", category.Description)
        );
    }
}