using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Library.DataAccess
{
    public class DataBase
    {
        //Open Connection

        private SqlConnection _con;

        private readonly string _connectionString;
        
        public DataBase(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string bulunamadı.");

            _con = new SqlConnection(_connectionString);
            _con.Open();
        }

        /*API ayağa kalkınca DI IConfiguration verir →
         DefaultConnection okunur → sınıfta saklanır.*/

        private SqlConnection CreateConnection()
        {
            //Singleton Pattern 

            if(_con == null)
            {
                _con = new SqlConnection(_connectionString);
                _con.Open();
            }

            return _con;
        }//her işlem için yeni sql connection 
        //private çünkü dışardan controller connectionun access olmasını istemeyiz

        //tek değer döndür
        public object? ExecuteScalar(string procedureName , params SqlParameter[] parameters )
        {
            //using var connection = CreateConnection();
            using var command = new SqlCommand(procedureName, _con);

            command.CommandType = CommandType.StoredProcedure;

            if (parameters is { Length:>0})
            
               command.Parameters.AddRange(parameters);
           
            return command.ExecuteScalar();
        }

        //satırları okur(liste/login)
        public SqlDataReader ExecuteReader (string procedureName , params SqlParameter[] parameters)
        {
            //var connection = CreateConnection();
            var command = new SqlCommand(procedureName, _con);
            command.CommandType = CommandType.StoredProcedure;

            if (parameters is {Length : > 0 })
                command.Parameters.AddRange(parameters);

            return command.ExecuteReader();
           
        }

        //insert-update-delete ----- etkilenen satir sayisi 
        public int ExecuteNonQuery(string procedureName , params SqlParameter[] parameters)
        {
            //using var connection = CreateConnection();
            using var command = new SqlCommand(procedureName, _con);
            command.CommandType = CommandType.StoredProcedure;

            if (parameters is { Length: > 0 })
                command.Parameters.AddRange(parameters);

            return command.ExecuteNonQuery();
        }
    }
}
