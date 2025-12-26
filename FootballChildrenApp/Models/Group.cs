using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace FootballChildrenApp.Models
{
    public class Group
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название группы обязательно")]
        [Display(Name = "Название группы")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Возрастная категория обязательна")]
        [Display(Name = "Возрастная категория")]
        public string AgeCategory { get; set; }

        [Display(Name = "Описание")]
        public string Description { get; set; }

        // Навигационные свойства
        public ICollection<Child> Children { get; set; } = new List<Child>();
        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    }
}