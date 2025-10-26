using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SimpleTaskBoard.src.SimpleTaskBoard.Core.Models
{
    public class Column
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();


        [Required]
        [MaxLength(50)]
        public string Name { get; set; }


        public int SortOrder { get; set; }

        [JsonIgnore]
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}