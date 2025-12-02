using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BlazorAppLb3.DTOs
{
    public class FileDto
    {
            public int Id { get; set; }

            public string Name { get; set; }

            public double Size { get; set; }

        public string FolderName { get; set; }     
    }
}
