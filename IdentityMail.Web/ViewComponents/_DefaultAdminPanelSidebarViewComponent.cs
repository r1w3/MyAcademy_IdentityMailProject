using Microsoft.AspNetCore.Mvc;

namespace IdentityMail.Web.ViewComponents
{
    public class _DefaultAdminPanelSidebarViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}
