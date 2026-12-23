using Microsoft.AspNetCore.Mvc;

namespace IdentityMail.Web.ViewComponents
{
    public class _DefaultAdminHeaderViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}
