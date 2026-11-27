using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CrochetHeaven.Models
{
    public class LiveLessonAttendance
    {
        public int LiveLessonAttendanceID { get; set; }
        public int LiveLessonSessionID { get; set; }
        public int UserID { get; set; }
        public DateTime JoinedAt { get; set; }

        public virtual LiveLessonSession Session { get; set; }
        public virtual User User { get; set; }
    }

}