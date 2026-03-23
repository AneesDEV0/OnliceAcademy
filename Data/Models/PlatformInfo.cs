using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Data.Models
{
    public class PlatformInfo
    {
        [Key, Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string TermsAndConditions { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string AboutUs { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string ContactUs { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string WhatsAppSupport { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string FacebookLink { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string InstagramLink { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string TelegramLink { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string YouTubeChannelLink { get; set; }

        public DateTime LastUpdated { get; set; }
    }
}
