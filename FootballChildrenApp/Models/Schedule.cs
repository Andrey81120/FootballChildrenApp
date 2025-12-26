using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FootballChildrenApp.Models
{
    public class Schedule
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Дата и время обязательны")]
        [Display(Name = "Дата и время занятия")]
        [DataType(DataType.DateTime)]
        public DateTime DateTime { get; set; }

        [Required(ErrorMessage = "Продолжительность обязательна")]
        [Display(Name = "Продолжительность (минуты)")]
        [Range(30, 180, ErrorMessage = "Продолжительность должна быть от 30 до 180 минут")]
        public int Duration { get; set; }

        [Display(Name = "Описание занятия")]
        public string Description { get; set; }

        // Связь с группой
        [Display(Name = "Группа")]
        [Range(1, int.MaxValue, ErrorMessage = "Выберите группу")] // Используем Range вместо Required
        public int GroupId { get; set; }

        [ForeignKey("GroupId")]
        public Group Group { get; set; }

        // Связь с посещаемостью
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}