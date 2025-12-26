using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FootballChildrenApp.Models
{
    public class Child
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя обязательно")]
        [Display(Name = "Имя")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Фамилия обязательна")]
        [Display(Name = "Фамилия")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Дата рождения обязательна")]
        [Display(Name = "Дата рождения")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [Display(Name = "Контактный телефон родителя")]
        [Phone(ErrorMessage = "Неверный формат телефона")]
        public string ParentPhone { get; set; }

        [Display(Name = "Email родителя")]
        [EmailAddress(ErrorMessage = "Неверный формат email")]
        public string ParentEmail { get; set; }

        // Связь с группой - ДОБАВЬТЕ [Required]
        [Display(Name = "Группа")]
        public int GroupId { get; set; }

        [ForeignKey("GroupId")]
        public Group Group { get; set; }

        // Связь с посещаемостью
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

        // Вычисляемое свойство для полного имени
        [NotMapped]
        public string FullName => $"{LastName} {FirstName}";
    }
}