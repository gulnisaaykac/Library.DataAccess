using Library.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DataAccess;
    public class UserRepository
    {
        private readonly DataBase _db;
        private readonly PasswordHasher<object> _hasher = new();
        public UserRepository(DataBase db)
        {
            _db = db;
        }
        public LoginResult? Login(string name, string password)
        {
            LoginResult? result = null;
            string? passwordHash = null;
            using var reader = _db.ExecuteReader(
                "sp_Login",
                new SqlParameter("@Name", name)
            );
            while (reader.Read())
            {
                if (result == null)
                {
                    result = new LoginResult
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Surname = reader.GetString(reader.GetOrdinal("Surname")),
                    };
                    passwordHash = reader.GetString(reader.GetOrdinal("Password"));
                }
                if (!reader.IsDBNull(reader.GetOrdinal("GroupId")))
                {
                    result.Groups.Add(new GroupInfo
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("GroupId")),
                        GroupName = reader.GetString(reader.GetOrdinal("GroupName")),
                    });
                }
            }
            if (result == null || passwordHash == null)
                return null;
            var verify = _hasher.VerifyHashedPassword(new object(), passwordHash, password);
            if (verify == PasswordVerificationResult.Failed)
                return null;
            return result;
        }
        public int Register(string name, string surname, string password)
        {
            var hash = _hasher.HashPassword(new object(), password);
            var newId = _db.ExecuteScalar(
                "sp_RegisterUser",
                new SqlParameter("@Name", name),
                new SqlParameter("@Surname", surname),
                new SqlParameter("@Password", hash)
            );
            return Convert.ToInt32(newId);
        }
        public List<UserListItem> GetUsers()
        {
            var users = new Dictionary<int, UserListItem>();
            using var reader = _db.ExecuteReader("sp_GetUsers");
            while (reader.Read())
            {
                var id = reader.GetInt32(reader.GetOrdinal("Id"));
                if (!users.TryGetValue(id, out var item))
                {
                    item = new UserListItem
                    {
                        Id = id,
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Surname = reader.GetString(reader.GetOrdinal("Surname")),
                    };
                    users[id] = item;
                }
                if (!reader.IsDBNull(reader.GetOrdinal("GroupId")))
                {
                    item.Groups.Add(new GroupInfo
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("GroupId")),
                        GroupName = reader.GetString(reader.GetOrdinal("GroupName")),
                    });
                }
            }
            return users.Values.ToList();
        }
        public int AddUserToAdmin(int userId)
        {
            var result = _db.ExecuteScalar(
                "sp_AddUserToAdmin",
                new SqlParameter("@UserId", userId)
            );
            return Convert.ToInt32(result);
        }
    }
