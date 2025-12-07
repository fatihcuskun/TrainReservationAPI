    namespace TrainReservationAPI.Models
    {
        public class ReservationResponse
        {
            public bool RezervasyonYapilabilir {  get; set; }

            //Navi
            public List<YerlesimAyrinti> YerlesimAyrinti { get; set; } = new();
        }
    }
