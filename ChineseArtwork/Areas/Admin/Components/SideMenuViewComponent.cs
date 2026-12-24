using Microsoft.AspNetCore.Mvc;

namespace ChineseArtwork.Areas.Admin.Components
{
    public class SideMenuViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
