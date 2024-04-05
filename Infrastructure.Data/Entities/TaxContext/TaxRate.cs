using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Infrastructure.Data.Entities.TaxContext
{
    public class TaxRate
    {
        [Key]
        [Required]
        [Description("Unique identifier for the tax rate.")]
        public int Id { get; set; }

        [Required]
        [Description("Foreign key referencing the country for which the tax rate applies.")]
        public int FkCountryId { get; set; }

        [Required]
        [MaxLength(10)]
        [Description("Code representing the tax rate.")]
        public string RateCode { get; set; }

        [Required]
        [Description("Actual rate value.")]
        public decimal Rate { get; set; }

        [Required]
        [Description("Indicates whether the tax rate is currently active.")]
        public bool IsActive { get; set; }
    }
}