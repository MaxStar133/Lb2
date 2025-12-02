using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Text.Json.Serialization;

namespace Lb2.DataBase.Models
{
    public class File
    {
        [Key]
        [Required]
        public  int Id { get; set; }

        public  string? Name { get; set; }

        public double Size { get; set; }

        [ForeignKey("Folder")]
        public int FolderId { get; set; }

        [JsonIgnore]
        public virtual Folder Folder { get; set; }
    }
}

