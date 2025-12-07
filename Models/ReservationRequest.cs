namespace TrainReservationAPI.Models
{
    public class ReservationRequest
    {
        //Navi
        public Tren Tren { get; set; }

        public int RezervasyonYapilacakKisiSayisi { get; set; }

        public bool KisilerFarkliVagonlaraYerlestirilebilir {  get; set; }
    }
}
