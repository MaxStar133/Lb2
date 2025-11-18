using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lb2.DataBase.Models
{
    public class Folder
    {
        [Key]
        [Required]
        public int Id { get; set; }

        public string? Name { get; set; }

        public virtual ICollection<File> Files { get; set; } = new List<File>();
    }
}
