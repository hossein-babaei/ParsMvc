using System.ComponentModel.DataAnnotations;

namespace PMVC.Data
{
    public class Config
    {
        [Key]
        public int Id { get; set; }

        [StringLength(256)]
        public string MailSmtpDomain { get; set; }

        [StringLength(256)]
        public string MailUserName { get; set; }

        [StringLength(256)]
        public string MailPassword { get; set; }

        [StringLength(256)]
        public string MailDisplayName { get; set; }
    }
}
