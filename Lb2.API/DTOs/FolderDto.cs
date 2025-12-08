using System.ComponentModel.DataAnnotations;

namespace Lb2.API.DTOs
{
    public record FolderDto
    {
        public int Id { get; init; }
        public string Name { get; init; }
        public List<FileDto>? Files { get; init; }
    }
}
