using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Dtos;
using YapayZekaEntegrasyonu.Entities;


namespace YapayZekaEntegrasyonu.Controllers
{
    public class KullaniciKaydiController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public KullaniciKaydiController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult KullaniciOlustur()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> KullaniciOlustur(CreateUserRegisterDto createUserRegisterDto)
        {
            AppUser appUser = new AppUser()
            {
                Ad = createUserRegisterDto.Ad,
                Soyad = createUserRegisterDto.Soyad,
                UserName = createUserRegisterDto.KullaniciAdi, // HATA ÇÖZÜMÜ: KullaniciAdi yerine UserName olmalı
                Email = createUserRegisterDto.Email,
                ImageUrl = "test",
                Aciklama = "Açıklama"
            };

            await _userManager.CreateAsync(appUser, createUserRegisterDto.Sifre);
            return RedirectToAction("KullaniciList"); // HATA ÇÖZÜMÜ: Eğer bu Action mevcutsa kırmızı söner
        }

    }
}
