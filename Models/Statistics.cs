namespace BeFit.Models
{
    public class Statistics
    {
        public string ExerciseTypeName { get; set; } = string.Empty;
        public int CountSessions { get; set; }
        public int TotalReps { get; set; }
        public double? AvgWeight { get; set; }
        public double? MaxWeight { get; set; }
    }
}
