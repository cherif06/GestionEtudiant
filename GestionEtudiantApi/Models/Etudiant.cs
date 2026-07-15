using System.ComponentModel.DataAnnotations;

namespace GestionEtudiant.Models
{
    public class Etudiant
    {

        [Key]
        public  int Id { get; set; }
        public required string Nom { get; set; }
        public required string Prenom { get; set; }

        public required string Email { get; set; }
    }
}
