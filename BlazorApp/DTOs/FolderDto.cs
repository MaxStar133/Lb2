using System.ComponentModel.DataAnnotations;

namespace BlazorApp.DTOs
{
    public class FolderDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<FileDto>? Files { get; init; }
    }
}
