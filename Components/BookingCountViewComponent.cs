using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TurfTime.Web.Repositories;

namespace TurfTime.Web.Components
{
    public class BookingCountViewComponent : ViewComponent
    {
        private readonly IBookingRepository _bookings;

        public BookingCountViewComponent(IBookingRepository bookings)
        {
            _bookings = bookings;
        }

        public IViewComponentResult Invoke()
        {
            if (!UserClaimsPrincipal.IsInRole("Player"))
                return Content("");

            var uid = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier)!;
            int count = _bookings.GetByPlayer(uid).Count;
            return View(count);
        }
    }
}