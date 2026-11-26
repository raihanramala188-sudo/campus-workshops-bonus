using System.ComponentModel.DataAnnotations;

namespace WorkshopsSite.Models
{
    public class CreateWorkshopsViewModel
    {
       public List<WorkshopInput> Workshops { get; set; } = [];
    }

    public class WorkshopInput
    {
        [Required, StringLength(80)]
        public string Title { get; set; } = "";

        [Required, StringLength(60)]
        public string Category { get; set; } = "";

        // Nullable value types let validation distinguish a missing entry from a real zero.
        [Required, DataType(DataType.Date)]
        public DateOnly? Date { get; set; }

        [Required, StringLength(60)]
        public string Room { get; set; } = "";

        [Required, StringLength(240)]
        public string Description { get; set; } = "";

        [Required, StringLength(60)]
        public string Level { get; set; } = "";

        [Required, Range(1, 240), Display(Name = "Duration in minutes")]
        public int? DurationMinutes { get; set; }

        [Required, Range(0, int.MaxValue), Display(Name = "Seats left")]
        public int? SeatsLeft { get; set; }
    }
}
