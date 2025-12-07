namespace TrainReservationAPI.Models
{
    public class Tren
    {
        public int Id { get; set; }

        public string Ad {  get; set; }

        //Navi
        public List<Vagon> Vagonlar { get; set; }
    }
}
