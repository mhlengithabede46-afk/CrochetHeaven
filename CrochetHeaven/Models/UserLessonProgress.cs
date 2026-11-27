using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CrochetHeaven.Models
{
    public class UserLessonProgress
    {
        public int UserLessonProgressID { get; set; }

        // 🔑 Who is doing the lesson
        public int UserID { get; set; }

        // 🔗 Step tracking (optional for now, future-proof)
        public int? LessonStepID { get; set; }

        // 🔗 Fallback when using static steps
        public int LessonID { get; set; }
        public int StepOrder { get; set; } // Step number 1–5

        // 🧩 Progress state
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }

        // 📊 Optional: track total time spent or notes
        public double? TimeSpentMinutes { get; set; } // Future analytics
        public string Notes { get; set; } // Optional feedback or notes

        // 🔗 Navigation props (optional)
        public virtual Lesson Lesson { get; set; }
        public virtual LessonStep LessonStep { get; set; }
    }
}