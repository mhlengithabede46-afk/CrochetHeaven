using System;

namespace CrochetHeaven.Models
{
    public class LiveLessonSession
    {
        public int LiveLessonSessionID { get; set; }
        public int LessonID { get; set; }
        public int InstructorID { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        public DateTime ScheduledAt { get; set; }
        public bool IsLive { get; set; }

        // Jitsi meeting URL (auto-generated)
        public string StreamUrl { get; set; }

        public DateTime? EndedAt { get; set; }

        // Navigation property
        public virtual Lesson Lesson { get; set; }
    }
}
