using Microsoft.AspNetCore.Mvc;

namespace IdentityMail.Web.Components
{
    public class _DefaultSidebarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
