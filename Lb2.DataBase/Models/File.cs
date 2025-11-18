using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Lb2.DataBase.Models
{
    public class File
    {
        [Key]
        [Required]
        public  int Id { get; set; }

        public  string? Name { get; set; }

        [ForeignKey("Folder")]
        public int FolderId { get; set; }

        public virtual Folder Folder { get; set; }
    }
}

