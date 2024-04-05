using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Infrastructure.Data.Models
{
    public class TaxBracketLine
    {
        [Key]
        [Required]
        [Description("Unique identifier for the tax bracket line.")]
        public int Id { get; set; }

        [Required]
        [Description("Foreign key referencing the tax bracket.")]
        public int FkTaxBracketId { get; set; }

        [Required]
        [Description("Order number of the tax bracket line.")]
        public int OrderNumber { get; set; }

        [Required]
        [Description("Lower limit of the tax bracket.")]
        public decimal LowerLimit { get; set; }

        [Required]
        [Description("Upper limit of the tax bracket.")]
        public decimal UpperLimit { get; set; }

        [Required]
        [Description("Tax rate for the tax bracket line.")]
        public decimal Rate { get; set; }
    }
}