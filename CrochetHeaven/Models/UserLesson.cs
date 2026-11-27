using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrochetHeaven.Models
{
    public class UserLesson
    {
        public int UserLessonID { get; set; }

        public int UserID { get; set; }
        public int LessonID { get; set; }

        public DateTime DateJoined { get; set; }

        // ✅ New field to track when user completes the lesson
        public DateTime? DateCompleted { get; set; }

        public bool IsCompleted { get; set; }

        // ✅ Navigation Properties
        [ForeignKey("LessonID")]
        public virtual Lesson Lesson { get; set; }

        [ForeignKey("UserID")]
        public virtual User User { get; set; }
    }
}
