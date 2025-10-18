using System.ComponentModel.DataAnnotations;

namespace SharpInsights.Api.Models
{
    public class LocalSolutionAnalysis
    {
        [Required]
        public IFormFile? Zip { get; set; }
    }
}
