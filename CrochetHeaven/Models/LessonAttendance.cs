using System;

namespace CrochetHeaven.Models
{
    public class LessonAttendance
    {
        public int LessonAttendanceID { get; set; }
        public int LessonID { get; set; }
        public int UserID { get; set; }

        public double ProgressPercent { get; set; } // how much of the video was watched
        public bool IsCompleted { get; set; }
        public DateTime LastUpdated { get; set; }

        // Optional navigation
        public virtual Lesson Lesson { get; set; }
        public virtual User User { get; set; }
    }
}
