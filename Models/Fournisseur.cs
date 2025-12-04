namespace Models
{
    using System.ComponentModel.DataAnnotations;

    public class Fournisseur
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du fournisseur est obligatoire")]
        public required string Nom { get; set; }

        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Le téléphone du fournisseur est obligatoire")]
        [RegularExpression(@"^\d{1,9}$", ErrorMessage = "Le téléphone doit contenir au maximum 9 chiffres et uniquement des chiffres")]
        public required string telephone { get; set; }

        public List<Approvisionnement> Approvisionnements { get; set; } = new();
    }
}
