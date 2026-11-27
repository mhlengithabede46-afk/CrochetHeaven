using System;
using System.Collections.Generic;

namespace CrochetHeaven.Models
{
    public class Lesson
    {
        public int LessonID { get; set; }

        // --- Core Lesson Data ---
        public string Title { get; set; }
        public string Description { get; set; }
        public string DifficultyLevel { get; set; }
        public string VideoUrl { get; set; }

        public int CreatedByID { get; set; }
        public DateTime DateAdded { get; set; }

        // --- Hard-coded Steps (up to 5) ---
        public string Step1Title { get; set; }
        public string Step1Description { get; set; }

        public string Step2Title { get; set; }
        public string Step2Description { get; set; }

        public string Step3Title { get; set; }
        public string Step3Description { get; set; }

        public string Step4Title { get; set; }
        public string Step4Description { get; set; }

        public string Step5Title { get; set; }
        public string Step5Description { get; set; }
    }

    public class LessonStep
    {
        public int LessonStepID { get; set; }
        public int LessonID { get; set; }

        // --- Core step details ---
        public string StepTitle { get; set; }
        public string StepDescription { get; set; }
        public int StepOrder { get; set; }

        // --- Classification System ---
        public string StepGroup { get; set; } // e.g. "Foundation", "Pattern Work", "Finishing Touches"
        public string StepCategory { get; set; } // optional, e.g. "Basic Stitches", "Decorative"

        // --- Optional media ---
        public string ImageUrl { get; set; }
        public string VideoSnippet { get; set; }

        // --- System meta ---
        public bool IsMandatory { get; set; }
        public DateTime DateAdded { get; set; }

        // Relationship
        public virtual Lesson Lesson { get; set; }
    }
}
