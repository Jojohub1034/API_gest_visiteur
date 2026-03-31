namespace API_gest_visiteur.Models
{
    public class Mvisiteur
    {
        public int Id_visiteur { get; set; }
        public string Nom { get; set; }= string.Empty;
        public int Nombre_jours { get; set; }
        public decimal Tarif_journalier { get; set; }
        // Calcul du coût total pour le visiteur
        public decimal Tarif_total => Nombre_jours * Tarif_journalier;


    }

    public class VisiteurStats
    {
        public decimal TarifTotalGlobal { get; set; }
        public decimal TarifMin { get; set; }
        public decimal TarifMax { get; set; }
    }
}
