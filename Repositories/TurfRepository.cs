using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using TurfTime.Web.Models;

namespace TurfTime.Web.Repositories
{
    public class TurfRepository : Repository<Turf>, ITurfRepository
    {
        private readonly IMemoryCache _cache;
        private const string CacheKey = "turfs_all";

        public TurfRepository(IConfiguration config, IMemoryCache cache) : base(config)
        {
            _cache = cache;
        }

        public override List<Turf> GetAll()
        {
            return _cache.GetOrCreate(CacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                return base.GetAll();
            })!;
        }

        public override void Add(Turf t) { base.Add(t); _cache.Remove(CacheKey); }
        public override void Update(Turf t) { base.Update(t); _cache.Remove(CacheKey); }
        public override void Delete(int id) { base.Delete(id); _cache.Remove(CacheKey); }

        public List<Turf> Search(string? sport, string? city)
        {
            using var conn = new SqlConnection(_cs);
            return conn.Query<Turf>(
                @"SELECT * FROM Turfs
                  WHERE (@Sport IS NULL OR Sport = @Sport)
                    AND (@City IS NULL OR City = @City)",
                new { Sport = sport, City = city }).ToList();
        }
    }
}