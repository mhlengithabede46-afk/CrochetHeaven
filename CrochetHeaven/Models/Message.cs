using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrochetHeaven.Models
{
    public class Message
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MessageID { get; set; }

        [Required]
        public string SenderId { get; set; }

        [Required]
        public string ReceiverId { get; set; }

        [Required]
        [StringLength(1000)]
        public string MessageContent { get; set; }

        public DateTime DateSent { get; set; } = DateTime.Now;

        public bool IsRead { get; set; } = false;

        public string AudioFilePath { get; set; }

        public bool IsVoiceNote { get; set; } = false;
    }
}
