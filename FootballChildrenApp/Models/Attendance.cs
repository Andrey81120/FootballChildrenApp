using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FootballChildrenApp.Models
{
    public class Attendance
    {
        public int Id { get; set; }

        [Display(Name = "Присутствовал")]
        public bool IsPresent { get; set; }

        [Display(Name = "Примечание")]
        public string Note { get; set; }

        // Связь с ребенком
        public int ChildId { get; set; }

        [ForeignKey("ChildId")]
        public Child Child { get; set; }

        // Связь с расписанием
        public int ScheduleId { get; set; }

        [ForeignKey("ScheduleId")]
        public Schedule Schedule { get; set; }
    }
}