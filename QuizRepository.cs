using Library.DataAccess.Models;
using Microsoft.Data.SqlClient;

namespace Library.DataAccess;

public class QuizRepository
{
    private readonly DataBase _db;

    public QuizRepository(DataBase db) //constructor
    {
        _db = db;
    }

    public int InsertQuestion(QuizQuestion q) //kitap kaydedilirken 20 soruyu tek tek DB ye yazar 
    {
        var newId = _db.ExecuteScalar(
            "sp_InsertQuizQuestion",
            new SqlParameter("@BookId", q.BookId),
            new SqlParameter("@QuestionText", q.QuestionText),
            new SqlParameter("@OptionA", q.OptionA),
            new SqlParameter("@OptionB", q.OptionB),
            new SqlParameter("@OptionC", q.OptionC),
            new SqlParameter("@OptionD", q.OptionD),
            new SqlParameter("@CorrectOption", q.CorrectOption),
            new SqlParameter("@Explanation", (object?)q.Explanation ?? DBNull.Value), //açıklama yoksa hata vermesin diye
            new SqlParameter("@SortOrder", q.SortOrder)
        );

        return Convert.ToInt32(newId);
    }

    public List<QuizQuestion> GetByBookId(int bookId) //Quiz sayfası açılınca o kitabın soruluarını getirir
    {
        var list = new List<QuizQuestion>();

        using var reader = _db.ExecuteReader(
            "sp_GetQuizByBookId",
            new SqlParameter("@BookId", bookId)
        );

        while (reader.Read())
        {
            list.Add(new QuizQuestion
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                BookId = reader.GetInt32(reader.GetOrdinal("BookId")),
                QuestionText = reader.GetString(reader.GetOrdinal("QuestionText")),
                OptionA = reader.GetString(reader.GetOrdinal("OptionA")),
                OptionB = reader.GetString(reader.GetOrdinal("OptionB")),
                OptionC = reader.GetString(reader.GetOrdinal("OptionC")),
                OptionD = reader.GetString(reader.GetOrdinal("OptionD")),
                CorrectOption = reader.GetString(reader.GetOrdinal("CorrectOption")),
                Explanation = reader.IsDBNull(reader.GetOrdinal("Explanation"))
                    ? ""
                    : reader.GetString(reader.GetOrdinal("Explanation")),
                SortOrder = reader.GetInt32(reader.GetOrdinal("SortOrder")),
            });
        }

        return list;
    }
}