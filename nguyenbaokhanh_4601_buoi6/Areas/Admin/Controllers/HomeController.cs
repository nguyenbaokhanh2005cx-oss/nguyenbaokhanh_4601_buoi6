using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using nguyenbaokhanh_4601_buoi6.Models;

namespace nguyenbaokhanh_4601_buoi6.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
