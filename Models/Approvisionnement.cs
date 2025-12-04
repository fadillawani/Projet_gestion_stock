namespace Models
{
    using Models.Enum;
    public class Approvisionnement
    {
        public int Id { get; set; }

        public required string Reference { get; set; }
        
        public DateTime DateApprovisionnement { get; set; }

        public StatutAppro Statut { get; set; }


        public required string Observations { get; set; }

        public int FournisseurId { get; set; }
        public Fournisseur Fournisseur { get; set; } = null!;

        public int ArticleId { get; set; }
        public Article Article { get; set; } = null!;

        public int Quantite { get; set; }

        public decimal MontantTotal => Article.PrixUnitaire * Quantite;

        
    }
}
