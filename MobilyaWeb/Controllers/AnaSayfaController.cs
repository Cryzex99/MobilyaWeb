using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MobilyaWeb.Models;

namespace MobilyaWeb.Controllers
{
    public class AnaSayfaController : Controller
    {
        private readonly Context kole;

        public AnaSayfaController(Context context)
        {
            kole = context;
        }

        public async Task<IActionResult> Index()
        {
            var urunler = await kole.Urunler
                .AsNoTracking()
                .ToListAsync();

            return View(urunler);
        }
        [HttpPost]
        public IActionResult Sil(int id)
        {
            var urun = kole.Urunler.Find(id);

            if (urun != null)
            {
                kole.Urunler.Remove(urun);
                kole.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
