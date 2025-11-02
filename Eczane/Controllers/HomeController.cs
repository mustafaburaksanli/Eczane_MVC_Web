using Eczane.Context;
using Eczane.Models;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;

namespace Eczane.Controllers
{
    public class HomeController : Controller
    {
        private EczaneContext db = new EczaneContext();

        #region Giriş ve çıkış işlemleri
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string Email, string Sifre, string returnUrl)
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Sifre))
            {
                ViewBag.HataMesaji = "E-posta ve şifre boş olamaz!";
                return View();
            }

            var kullanici = db.Kullanicilar
                .Include(k => k.Rol)
                .FirstOrDefault(k => k.Email == Email && k.Sifre == Sifre);

            if (kullanici != null)
            {
                FormsAuthentication.SetAuthCookie(kullanici.Email, false);
                Session["KullaniciID"] = kullanici.KullaniciID;
                Session["KullaniciAdi"] = kullanici.Email;

                if (!string.IsNullOrEmpty(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.HataMesaji = "E-posta veya şifre hatalı!";
                return View();
            }
        }
        public ActionResult Cikis()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Login");
        }
        #endregion

        #region listeleme sayfaları
        public ActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "Admin,Eczaci")]
        public ActionResult Stok_Yonetimi(string searchTerm)
        {
            var ilaclar = db.Ilaclar.Include(i => i.Kategori).AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                ilaclar = ilaclar.Where(i => i.IlacAdi.Contains(searchTerm));
            }

            return View(ilaclar.ToList());
        }


        [Authorize(Roles = "Admin")]
        public ActionResult Hasta_Yonetimi(string searchTerm)
        {
            var hastalar = db.Hastalar.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                hastalar = hastalar.Where(h => h.Ad.Contains(searchTerm) || h.Soyad.Contains(searchTerm) || h.TcNo.Contains(searchTerm) || h.Telefon.Contains(searchTerm));
            }

            return View(hastalar.ToList());
        }

        [Authorize(Roles = "Admin,Eczaci")]
        public ActionResult Recete_Takip()
        {
            var receteler = db.Receteler
                .Include(r => r.Hasta)
                .Include(r => r.ReceteDetaylar)
                .ToList();

            foreach (var recete in receteler)
            {
                foreach (var receteDetay in recete.ReceteDetaylar)
                {
                    var ilac = db.Ilaclar
                        .FirstOrDefault(i => i.IlacID == receteDetay.IlacID);
                    receteDetay.Ilac = ilac;
                }
            }
            return View(receteler);
        }
        #endregion

        #region Ekleme işlemleri

        [Authorize(Roles = "Admin,Eczaci")]
        public ActionResult Stok_Ekle()
        {
            var kategoriler = db.Kategoriler.ToList();
            return View(kategoriler);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Eczaci")]
        public ActionResult Stok_Ekle(Ilac ilac)
        {
            if (ModelState.IsValid)
            {
                db.Ilaclar.Add(ilac);
                db.SaveChanges();
                return RedirectToAction("Stok_Yonetimi");
            }
            return View(ilac);
        }

        [HttpGet]
        public ActionResult Hasta_Ekle()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Hasta_Ekle(Hasta model)
        {
            if (ModelState.IsValid)
            {

                db.Hastalar.Add(model);
                db.SaveChanges();

                return RedirectToAction("Hasta_Yonetimi");
            }

            return View(model);
        }
        [HttpGet]
        public ActionResult Recete_Ekle()
        {
            ViewBag.Hastalar = db.Hastalar
       .ToList()
       .Select(h => new SelectListItem
       {
           Value = h.HastaID.ToString(),
           Text = h.Ad + " " + h.Soyad
       }).ToList();
            ViewBag.Ilaclar = new SelectList(db.Ilaclar.ToList(), "IlacID", "IlacAdi");

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Recete_Ekle(Recete model, int IlacID, int Miktar)
        {
            if (ModelState.IsValid)
            {
                db.Receteler.Add(model);
                db.SaveChanges();

                ReceteDetay detay = new ReceteDetay
                {
                    ReceteID = model.ReceteID,
                    IlacID = IlacID,
                    Miktar = Miktar
                };
                db.ReceteDetaylari.Add(detay);
                db.SaveChanges();

                return RedirectToAction("Recete_Takip");
            }

            ViewBag.Hastalar = new SelectList(db.Hastalar.ToList(), "HastaID", "AdSoyad");
            ViewBag.Ilaclar = new SelectList(db.Ilaclar.ToList(), "IlacID", "IlacAdi");
            return View(model);
        }


        #endregion

        #region Silme İşlemleri
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public ActionResult Recete_Sil(int id)
        {
            var recete = db.Receteler.Find(id);
            if (recete == null)
                return HttpNotFound();

            var detaylar = db.ReceteDetaylari.Where(d => d.ReceteID == id).ToList();
            foreach (var detay in detaylar)
                db.ReceteDetaylari.Remove(detay);

            db.Receteler.Remove(recete);
            db.SaveChanges();
            return RedirectToAction("Recete_Takip");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public ActionResult Hasta_Sil(int id)
        {
            var hasta = db.Hastalar.Find(id);
            if (hasta == null)
                return HttpNotFound();

            db.Hastalar.Remove(hasta);
            db.SaveChanges();
            return RedirectToAction("Hasta_Yonetimi");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public ActionResult Ilac_Sil(int id)
        {
            var ilac = db.Ilaclar.Find(id);
            if (ilac == null)
                return HttpNotFound();

            db.Ilaclar.Remove(ilac);
            db.SaveChanges();
            return RedirectToAction("Stok_Yonetimi");
        }

        [HttpGet]
        public ActionResult Kullanici_Sil(int id)
        {
            var kullanici = db.Kullanicilar.Find(id);
            if (kullanici == null)
                return HttpNotFound();

            db.Kullanicilar.Remove(kullanici);
            db.SaveChanges();
            return RedirectToAction("Kullanici_Liste");
        }

        #endregion

        #region Güncelleme işlemleri

        [HttpGet]
        public ActionResult Hasta_Duzenle(int id)
        {
            var hasta = db.Hastalar.Find(id);
            if (hasta == null)
                return HttpNotFound();

            return View(hasta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Hasta_Duzenle(Hasta model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Hasta_Yonetimi");
            }
            return View(model);
        }

        [HttpGet]
        public ActionResult Stok_Duzenle(int id)
        {
            var ilac = db.Ilaclar.Find(id);
            if (ilac == null)
                return HttpNotFound();

            ViewBag.Kategoriler = db.Kategoriler.ToList();
            return View(ilac);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Stok_Duzenle(Ilac model)
        {
            if (ModelState.IsValid)
            {
                db.Entry(model).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Stok_Yonetimi");
            }

            ViewBag.Kategoriler = db.Kategoriler.ToList();
            return View(model);
        }


        [HttpGet]
        public ActionResult Recete_Duzenle(int id)
        {
            var recete = db.Receteler.Find(id);
            if (recete == null)
                return HttpNotFound();

            ViewBag.Hastalar = db.Hastalar
                .ToList()
                .Select(h => new SelectListItem
                {
                    Value = h.HastaID.ToString(),
                    Text = h.Ad + " " + h.Soyad,
                    Selected = (h.HastaID == recete.HastaID)
                }).ToList();

            ViewBag.Ilaclar = db.Ilaclar
                .ToList()
                .Select(i => new SelectListItem
                {
                    Value = i.IlacID.ToString(),
                    Text = i.IlacAdi
                }).ToList();

            var detay = db.ReceteDetaylari.FirstOrDefault(d => d.ReceteID == id);
            if (detay != null)
            {
                ViewBag.Miktar = detay.Miktar;
                ViewBag.IlacID = detay.IlacID;
            }

            return View(recete);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Recete_Duzenle(Recete model, int IlacID, int Miktar)
        {
            if (ModelState.IsValid)
            {
                // Reçeteyi güncelle
                db.Entry(model).State = EntityState.Modified;

                // Reçeteye ait detay kaydını bul
                var detay = db.ReceteDetaylari.FirstOrDefault(d => d.ReceteID == model.ReceteID);
                if (detay != null)
                {
                    detay.IlacID = IlacID;
                    detay.Miktar = Miktar;
                    db.Entry(detay).State = EntityState.Modified;
                }

                db.SaveChanges();
                return RedirectToAction("Recete_Takip");
            }

            // ViewBag'ler yeniden yüklenmeli çünkü sayfa geri dönüyor
            ViewBag.Hastalar = db.Hastalar
                .ToList()
                .Select(h => new SelectListItem
                {
                    Value = h.HastaID.ToString(),
                    Text = h.Ad + " " + h.Soyad,
                    Selected = (h.HastaID == model.HastaID)
                }).ToList();

            ViewBag.Ilaclar = new SelectList(db.Ilaclar.ToList(), "IlacID", "IlacAdi", IlacID);
            ViewBag.Miktar = Miktar;

            return View(model);
        }

        #endregion
    }
}
