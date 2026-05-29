using Microsoft.AspNetCore.Mvc;

namespace chineseArtwork.Areas.Admin.Components
{
    public class BreadcrumbViewComponent : ViewComponent
    {
        private static readonly Dictionary<string, string> ControllerLabels = new()
        {
            ["Dashboard"]    = "儀表板",
            ["AboutMe"]      = "關於我",
            ["Dictionary"]   = "字典",
            ["FamousArtist"] = "知名藝術家",
            ["Group"]        = "社群",
            ["Member"]       = "會員",
            ["News"]         = "公告",
            ["Poetry"]       = "詩詞",
            ["Setting"]      = "設定",
        };

        private static readonly Dictionary<string, string> ActionLabels = new()
        {
            ["Create"]  = "新增",
            ["Edit"]    = "編輯",
            ["Details"] = "詳情",
        };

        // actions that represent the section root (no sub-level)
        private static readonly HashSet<string> RootActions =
            new(StringComparer.OrdinalIgnoreCase) { "Index", "List" };

        public IViewComponentResult Invoke()
        {
            var controller = RouteData.Values["controller"]?.ToString() ?? "";
            var action     = RouteData.Values["action"]?.ToString() ?? "";

            var items = new List<BreadcrumbItem>();
            var homeUrl = Url.Action("Index", "Dashboard", new { area = "Admin" })!;

            if (controller == "Dashboard")
            {
                items.Add(new BreadcrumbItem("首頁", homeUrl, true));
            }
            else
            {
                items.Add(new BreadcrumbItem("首頁", homeUrl, false));

                var sectionLabel = ControllerLabels.GetValueOrDefault(controller, controller);

                if (RootActions.Contains(action))
                {
                    items.Add(new BreadcrumbItem(sectionLabel, null, true));
                }
                else
                {
                    var listAction = controller == "Member" ? "List" : "Index";
                    var sectionUrl = Url.Action(listAction, controller, new { area = "Admin" })!;
                    items.Add(new BreadcrumbItem(sectionLabel, sectionUrl, false));

                    var actionLabel = ActionLabels.GetValueOrDefault(action, action);
                    items.Add(new BreadcrumbItem(actionLabel, null, true));
                }
            }

            return View(items);
        }
    }

    public record BreadcrumbItem(string Label, string? Url, bool IsActive);
}
