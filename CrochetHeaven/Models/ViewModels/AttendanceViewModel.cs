using System;
using CrochetHeaven.Models.ViewModels;
using CrochetHeaven.Models;

namespace CrochetHeaven.Models.ViewModels
{
    public class AttendanceViewModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime? EnrolledOn { get; set; }
        public bool IsCompleted { get; set; }
    }
}
