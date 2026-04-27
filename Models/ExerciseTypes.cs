using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseTypes
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Nazwa ćwiczenia jest wymagana.")]
        [MaxLength(255, ErrorMessage = "Nazwa ćwiczenia nie może przekraczać 255 znaków.")]
        [Display(Name = "Nazwa ćwiczenia")]
        public string Name { get; set; }

        public ICollection<ExerciseEntries> ExerciseEntries { get; set; } = new List<ExerciseEntries>();
    }
}
