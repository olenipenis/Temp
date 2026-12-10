using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabWork._12
{
    [Table("Genre")]
    public class Genre
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
