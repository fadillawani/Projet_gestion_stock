namespace Models
{
    using System.ComponentModel.DataAnnotations;

    public class Article
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La référence est obligatoire")]
        public required string Reference { get; set; }

        [Required(ErrorMessage = "Le libelle est obligatoire")]
        public required string libelle { get; set; }

        public decimal PrixUnitaire { get; set; }

        public List<Approvisionnement> Approvisionnements { get; set; } = new();
    }
}
