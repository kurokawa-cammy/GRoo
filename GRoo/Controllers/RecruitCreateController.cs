using Microsoft.AspNetCore.Mvc;
using GRoo.Models;
using GRoo.Services;
using System.Threading.Tasks;

namespace GRoo.Controllers
{
    public class RecruitCreateController : Controller
    {
        private readonly IRecruitService _recruitService;

        public RecruitCreateController(IRecruitService recruitService)
        {
            _recruitService = recruitService;
        }

        // GET: /RecruitCreate
        public IActionResult RecruitCreate()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecruitCreate(RecruitCreateModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var entity = await _recruitService.CreateAsync(model);
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "ìoò^íÜÇ…ÉGÉâÅ[Ç™î≠ê∂ÇµÇ‹ÇµÇΩÅB");
                return View(model);
            }

            return RedirectToAction("RecruitList", "RecruitList");
        }
    }
}
