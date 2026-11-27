using System;

namespace CrochetHeaven.Models
{
    public class LessonProgressViewModel
    {
        public int LessonID { get; set; }
        public string Title { get; set; }
        public string DifficultyLevel { get; set; }
        public string Description { get; set; }

        // ✅ From the UserLesson bridge
        public bool IsCompleted { get; set; }
        public DateTime? DateCompleted { get; set; }
    }
}
