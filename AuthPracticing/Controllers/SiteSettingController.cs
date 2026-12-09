using AuthPracticing.Models;
using AuthPracticing.Models.Context;
using AuthPracticing.ViewModels.SiteSetting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace AuthPracticing.Controllers
{
    public class SiteSettingController : Controller
    {
        private readonly AuthPracticingDbContext _context;
        private readonly IMemoryCache _memoryCache; 

        public SiteSettingController(AuthPracticingDbContext context, IMemoryCache memoryCache)
        {
            _context = context;
            _memoryCache = memoryCache;
        }

        public IActionResult Index()
        {
            var model = _context.SiteSettings.ToList();
            return View(model);
        }
        public IActionResult RoleValidationGuid()
        {
            var roleValidationGuidSetting = _context.SiteSettings.FirstOrDefault(g => g.Key == "RoleValidationGuid");
            var model = new RoleValidationViewModel()
            {
                Value = roleValidationGuidSetting?.Value,
                LastDateUpdated = roleValidationGuidSetting?.LastTimeChanged
            };
            return View();
        }

        [HttpPost]
        public IActionResult RoleValidationGuid(RoleValidationViewModel model)
        {
            var roleValidationGuidSetting = _context.SiteSettings.FirstOrDefault(g => g.Key == "RoleValidationGuid");
            if (roleValidationGuidSetting == null)
            {
                var roleValidation = new SiteSetting()
                {
                    Key = "RoleValidationGuid",
                    Value = Guid.NewGuid().ToString(),
                    LastTimeChanged = DateTime.Now
                };
                _context.SiteSettings.Add(roleValidation);
            }
            else
            {
                roleValidationGuidSetting.Value = Guid.NewGuid().ToString();
                roleValidationGuidSetting.LastTimeChanged = DateTime.Now;
                _context.Update(roleValidationGuidSetting);
            }

            _context.SaveChanges();
            _memoryCache.Remove("RoleValidationGuid");
            return RedirectToAction("Index");
        }
    }
}
