using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SimpleTaskBoard.src.SimpleTaskBoard.Core.Models
{
    public class TaskItem
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();


        [Required]
        [MaxLength(100)]
        public string Name { get; set; }


        [MaxLength(500)]
        public string Description { get; set; }


        public DateTime? Deadline { get; set; }


        public bool Favorite { get; set; } = false;


        public string? AttachmentUrl { get; set; }


        public int SortOrder { get; set; } = 0;


        [ForeignKey("Column")]
        public Guid ColumnId { get; set; }
        public Column? Column { get; set; }
    }
}