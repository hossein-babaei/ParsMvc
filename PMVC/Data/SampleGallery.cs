using System.ComponentModel.DataAnnotations;

namespace PMVC.Data
{
    public class SampleGallery
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        public string ImageName { get; set; }

        [Required]
        [StringLength(50)]
        public string SampleId { get; set; }
        public virtual Samples Sample { get; set; }
    }
}
