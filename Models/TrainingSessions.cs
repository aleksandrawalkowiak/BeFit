using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BeFit.Models
{
    public class TrainingSessions : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        [Display(Name = "Nazwa sesji treningowej")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        [Display(Name = "Data i czas rozpoczęcia")]
        public DateTime StartDateTime { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        [Display(Name = "Data i czas zakończenia")]
        public DateTime EndDateTime { get; set; }
        public string UserId { get; set; } = string.Empty;

        [Display(Name = "Użytkownik")]
        public IdentityUser? User { get; set; }

        public ICollection<ExerciseEntries> ExerciseEntries { get; set; } = new List<ExerciseEntries>();
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDateTime <= StartDateTime)
            {
                yield return new ValidationResult(
                    "Data i czas zakończenia muszą być późniejsze niż data i czas rozpoczęcia.",
                    new[] { nameof(EndDateTime) }
                );
            }
        }
    }
}
