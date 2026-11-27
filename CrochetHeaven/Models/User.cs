using System;
using System.ComponentModel.DataAnnotations;

namespace CrochetHeaven.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; }

        [Required, StringLength(255)]
        public string Password { get; set; }

        [StringLength(15)]
        public string PhoneNumber { get; set; }

        [StringLength(100)]
        public string Location { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateRegistered { get; set; } = DateTime.Now;
        public bool HasPaid { get; set; } // Simulated payment status

        // These are just plain string references, no FK
        public string AttendedLessons { get; set; } // e.g. "Lesson1, Lesson2"
        public string CompletedLessons { get; set; } // e.g. "Lesson1, Lesson3"
        public string ForumPosts { get; set; } // e.g. "Post1, Post2"
        public string RatingsGiven { get; set; } // e.g. "Instructor1:5, Instructor2:4"
    }
}
