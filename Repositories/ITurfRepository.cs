using TurfTime.Web.Models;

namespace TurfTime.Web.Repositories
{
    public interface ITurfRepository : IRepository<Turf>
    {
        List<Turf> Search(string? sport, string? city);
    }
}