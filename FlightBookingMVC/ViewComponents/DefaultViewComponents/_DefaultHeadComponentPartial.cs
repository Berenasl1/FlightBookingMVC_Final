using Microsoft.AspNetCore.Mvc;

namespace FlightBookingMVC.ViewComponents.DefaultViewComponents
{
    public class _DefaultHeadComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View(); 

        }

    }
}
