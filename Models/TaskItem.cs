using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementSystem.Models
{
    public enum Status
    {
        Pending,
        InProgress,
        Completed,
    }
    public enum Priority
    {
        Low,
        Medium,
        High
    }
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public Priority Priority { get; set; } // low medium high
        public Status Status { get; set; }
        public string? Report { get; set; }

        [ForeignKey ("User")]
        public int UserId { get; set; }

        public User User { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; }


    }
}
