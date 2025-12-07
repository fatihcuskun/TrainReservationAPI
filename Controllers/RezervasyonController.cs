using Microsoft.AspNetCore.Mvc;
using TrainReservationAPI.Models;

namespace TrainReservationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RezervasyonController : ControllerBase
    {
        [HttpPost]
        public IActionResult RezervasyonYap(ReservationRequest request)
        {
            
            ReservationResponse response = new ReservationResponse();

            int talep = request.RezervasyonYapilacakKisiSayisi;

            // %70 hesaplama
            var uygunVagonlar = request.Tren.Vagonlar
                .Select(v => new
                {
                    v.Ad,
                    MaxDolu = (int)(v.Kapasite * 0.70),
                    BosKoltuk = (int)(v.Kapasite * 0.70) - v.DoluKoltukAdet
                })
                .Where(x => x.BosKoltuk > 0)
                .ToList();

            // aynı vagon kontrolü
            if (!request.KisilerFarkliVagonlaraYerlestirilebilir)
            {
                foreach (var vagon in uygunVagonlar)
                {
                    if (vagon.BosKoltuk >= talep)
                    {
                        response.RezervasyonYapilabilir = true;

                        YerlesimAyrinti yerlesim = new YerlesimAyrinti
                        {
                            VagonAdi = vagon.Ad,
                            KisiSayisi = talep
                        };

                        response.YerlesimAyrinti.Add(yerlesim);
                        return Ok(response);
                    }
                }

                response.RezervasyonYapilabilir = false;
                return Ok(response);
            }

            int kalan = talep;

            foreach (var vagon in uygunVagonlar)
            {
                if (kalan <= 0)
                    break;

                int alinacak = Math.Min(vagon.BosKoltuk, kalan);

                if (alinacak > 0)
                {
                    YerlesimAyrinti yerlesim = new YerlesimAyrinti
                    {
                        VagonAdi = vagon.Ad,
                        KisiSayisi = alinacak
                    };

                    response.YerlesimAyrinti.Add(yerlesim);
                    kalan -= alinacak;
                }
            }

            if (kalan == 0)
            {
                response.RezervasyonYapilabilir = true;
            }
            else
            {
                response.RezervasyonYapilabilir = false;
                response.YerlesimAyrinti.Clear();
            }

            return Ok(response);
        }
    }
}
