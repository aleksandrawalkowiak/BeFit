using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeFit.Models
{
    public class ExerciseEntries
    {
        public int Id { get; set; }

        //Relacja do sesji treningowej
        [Required]
        [Display(Name = "Sesja treningowa")]
        public int TrainingSessionId { get; set; }

        [ForeignKey(nameof(TrainingSessionId))]
        public TrainingSessions TrainingSession { get; set; } = null!;

        //Relacja do typu ćwiczenia
        [Required]
        [Display(Name = "Typ ćwiczenia")]
        public int ExerciseTypeId { get; set; }

        [ForeignKey(nameof(ExerciseTypeId))]
        public ExerciseTypes ExerciseType { get; set; } = null!;

        //Obciążenia w kilogramach
        [Range(0,1000, ErrorMessage = "Obciążenie musi być między 0 a 1000 kg.")]
        [Display(Name = "Obciążenie (kg)")]
        public double? Weight { get; set; }

        //Liczba serii
        [Range(1, 100, ErrorMessage = "Liczba serii musi być w zakresie 1–100")]
        [Display(Name = "Liczba serii")]
        public int Sets { get; set; }

        //Liczba powtórzeń 
        [Range(0, 1000, ErrorMessage = "Liczba powtórzeń musi być między 0 a 100.")]
        [Display(Name = "Liczba powtórzeń")]
        public int? Reps { get; set; }

    }
}
