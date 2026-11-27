using System;
using System.Collections.Generic;
using System.Data.Entity; // required for DbContext and DbSet

namespace CrochetHeaven.Models
{
    public class CrochetHeavenDBCXT : DbContext
    {
        // Constructor that sets your connection string name
        public CrochetHeavenDBCXT() : base("CrochetHeavenDBCXT")
        {
        }

        // === CURRENT TABLES ===
        public DbSet<User> Users { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<UserLesson> UserLessons { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<ForumPost> ForumPosts { get; set; }
        public DbSet<LessonStep> LessonSteps { get; set; }
        public DbSet<UserLessonProgress> UserLessonProgresses { get; set; }
        public DbSet<LessonAttendance> LessonAttendances { get; set; }
        public DbSet<LiveLessonSession> LiveLessonSessions { get; set; }
        public DbSet<LiveLessonAttendance> LiveLessonAttendances { get; set; }



        // === OVERRIDES (optional but useful) ===
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
