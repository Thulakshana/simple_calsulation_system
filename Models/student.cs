using System.ComponentModel.DataAnnotations;

namespace api.Models
{
    public class student
    {
        public int id { get; set; }

        [Required]
        public string name { get; set; } = "";

        [Range(1, 100, ErrorMessage = "markone must be between 1 and 100")]
        public int markone { get; set; }

        [Range(1, 100, ErrorMessage = "marktwo must be between 1 and 100")]
        public int marktwo { get; set; }

        public int markone_double { get; set; }

        public int marktwo_double { get; set; }
    }
}