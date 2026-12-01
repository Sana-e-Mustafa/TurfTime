using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using Dapper;
using Microsoft.Data.SqlClient;

namespace TurfTime.Web.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly string _cs;
        protected readonly string _table = typeof(T).Name + "s";

        public Repository(IConfiguration config)
        {
            _cs = config.GetConnectionString("DefaultConnection")!;
        }

        private static List<PropertyInfo> Columns() =>
            typeof(T).GetProperties()
                .Where(p => p.Name != "Id" && p.CanWrite && p.GetCustomAttribute<NotMappedAttribute>() == null)
                .ToList();

        public virtual List<T> GetAll()
        {
            using var conn = new SqlConnection(_cs);
            return conn.Query<T>($"SELECT * FROM {_table}").ToList();
        }

        public virtual T? GetById(int id)
        {
            using var conn = new SqlConnection(_cs);
            return conn.QueryFirstOrDefault<T>($"SELECT * FROM {_table} WHERE Id = @id", new { id });
        }

        public virtual void Add(T entity)
        {
            var cols = Columns();
            var names = string.Join(", ", cols.Select(c => c.Name));
            var values = string.Join(", ", cols.Select(c => "@" + c.Name));
            using var conn = new SqlConnection(_cs);
            conn.Execute($"INSERT INTO {_table} ({names}) VALUES ({values})", entity);
        }

        public virtual void Update(T entity)
        {
            var sets = string.Join(", ", Columns().Select(c => $"{c.Name} = @{c.Name}"));
            using var conn = new SqlConnection(_cs);
            conn.Execute($"UPDATE {_table} SET {sets} WHERE Id = @Id", entity);
        }

        public virtual void Delete(int id)
        {
            using var conn = new SqlConnection(_cs);
            conn.Execute($"DELETE FROM {_table} WHERE Id = @id", new { id });
        }
    }
}