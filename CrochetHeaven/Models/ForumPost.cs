using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrochetHeaven.Models
{
    public class ForumPost
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PostID { get; set; }

        [Required]
        public int UserID { get; set; } // Linked to Users table (through Session)

        [Required, StringLength(100)]
        public string Title { get; set; }

        [Required]
        [DataType(DataType.MultilineText)]
        public string Content { get; set; }

        public DateTime DatePosted { get; set; } = DateTime.Now;

        public int Likes { get; set; } = 0;
        public int CommentsCount { get; set; } = 0;
    }
}
