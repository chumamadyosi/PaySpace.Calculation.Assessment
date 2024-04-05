using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Infrastructure.Data
{
    public class Country
    {
        [Key]
        [Required]
        [Description("Unique identifier for the country.")]
        public int PkCountryId { get; set; }


        [Required]
        [MaxLength(50)]
        [Description("Description of the country.")]
        public string Description { get; set; }

        [Required]
        [MaxLength(3)]
        [Description("Code representing the country.")]
        public string Code { get; set; }

        [Required]
        [MaxLength(4)]
        [Description("Tax regime of the country.")]
        public string TaxRegime { get; set; }
 
    }
}