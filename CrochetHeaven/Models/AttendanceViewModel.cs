using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CrochetHeaven.Models
{
    public class AttendanceViewModel
    {
        public string FullName { get; set; }     // comes from User.FullName
        public string LessonTitle { get; set; }  // comes from Lesson.Title
        public DateTime DateJoined { get; set; } // comes from UserLesson.DateJoined
        public bool IsCompleted { get; set; }    // from UserLesson.IsCompleted
    }
}
