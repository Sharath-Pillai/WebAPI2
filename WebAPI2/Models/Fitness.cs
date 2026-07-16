using System.ComponentModel.DataAnnotations;

namespace WebAPI2.Models
{
    public class Fitness
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Activy Type is required")]
        public string ActivityType { get; set; } //"Running","Yoga","Weightlifting","Cycling"

        [Required(ErrorMessage = "This field is required")]
        [Range(1,int.MaxValue,ErrorMessage = "Must be greaterthan 0")]


        public int DurationMinutes { get; set; }
        [Required(ErrorMessage = "This field is required")]

        public int CaloriesBurned { get; set; }
        [Required(ErrorMessage = "This field is required")]
        [DataType(DataType.DateTime,ErrorMessage = "Cannot be in the future")]

        public DateTime WorkoutDate { get; set; }
        public string Intensity { get; set; } //"Low","Medium","High"
    }
}
