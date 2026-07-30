using Library.DataAccess.Models;
using Microsoft.Data.SqlClient;

namespace Library.DataAccess;

public class CityRepository
{
    private readonly DataBase _db;
    /*  singleton paterni
        if null ise veri tabanından oku , değilse listeyi dön 
        private static List <string> _cities = null        */


    // Uygulama boyunca tek paylaşılan liste (= cache / Singleton mantığı)
    private static List<City>? _cities;  //tüm isteklerin ortak hafızası 

    public CityRepository(DataBase db)
    {
        _db = db;
    }

    public List<City> GetCities()
    {
        // Cache doluysa DB'ye gitme
        if (_cities != null)//2.istek memory
        {
            Console.WriteLine("CACHE: memoryden");
            return _cities;
        }

        // İlk kez: DB'den oku, cache'e koy
        Console.WriteLine("CACHE: DB'den");
        var list = new List<City>();

        using var reader = _db.ExecuteReader("sp_GetCities");
        while (reader.Read())
        {
            list.Add(new City
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
            });
        }

        _cities = list;
        return _cities;
    }

    public City EnsureCity(string name)
    {
        name = (name ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name))
            return new City { Id = 0, Name = "" };

        // Cache / DB listesinde var mi? (buyuk/kucuk harf farketmesin)
        var cities = GetCities();
        var existing = cities.FirstOrDefault(c =>
            string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));

        if (existing != null)
            return existing;

        // Yoksa ekle
        var newId = Convert.ToInt32(_db.ExecuteScalar(
            "sp_InsertCity",
            new SqlParameter("@Name", name)
        ));

        var city = new City { Id = newId, Name = name };

        // Cache'i guncelle (sonraki GetCities DB'ye gitmeden yeni sehri gorsun)
        _cities ??= new List<City>();
        _cities.Add(city);

        return city;
    }/*InsertCity------------Hep ekle (çift riski)
        EnsureCity-----------Varsa getir, yoksa ekle (garanti)*/
}