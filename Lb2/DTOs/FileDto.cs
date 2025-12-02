using Lb2.DataBase.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Lb2.API.DTOs
{
    public record FileDto
    {
            public int Id { get; init; }

            public string Name { get; init; }

            public double Size { get; init; }

        public string FolderName { get; init; }     
    }
}
