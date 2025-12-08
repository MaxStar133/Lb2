using Lb2.DataBase.Repositories;
using Microsoft.AspNetCore.Mvc;
using Lb2.DataBase.Models;
using Lb2.API.DTOs;

namespace Lb2.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FolderController(FolderRepository folderRepository) : Controller
    {
        private readonly FolderRepository _folderRepository = folderRepository;

        [HttpGet]
        public async Task<ActionResult<List<FolderDto>>> GetAllFolders()
        {
            var folders = await _folderRepository.GetAllFolders();

            if (folders == null || folders.Count == 0)
                return NotFound();

            var fileDtos = folders.Select(f => new FolderDto
            {
                Id = f.Id,
                Name = f.Name,
                Files = f.Files.Select(file => new FileDto
                {
                    Id = file.Id,
                    Name = file.Name,
                    Size = file.Size,
                    FolderName = f.Name
                }).ToList()
            }).ToList();

            return Ok(fileDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FolderDto>> GetFolderById(int id)
        {
            var folder = await _folderRepository.GetFolderById(id);
            if (folder == null) return NotFound();

            FolderDto folderDto = new()
            {
                Id = folder.Id,
                Name = folder.Name,
                Files = folder.Files.Select(file => new FileDto
                {
                    Id = file.Id,
                    Name = file.Name,
                    Size = file.Size,
                    FolderName = folder.Name
                }).ToList()
            };
            return Ok(folderDto);
        }

        [HttpPost]
        public async Task<IActionResult> PostFolder(FolderDto folderDto)
        {
            Folder folder = new()
            {
                Name = folderDto.Name,
            };
            await _folderRepository.PostFolder(folder);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutFolder(int id, FolderDto folderDto)
        {
            if (id != folderDto.Id) BadRequest();
            var folderIsNull = await _folderRepository.GetFolderById(id);
            if (folderIsNull is null) return NotFound();

            Folder folder = new()
            {
                Id = folderDto.Id,
                Name = folderDto.Name
            };
            await _folderRepository.UpdateFolderById(id, folder);
            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchFolder(int id, FolderDto folderDto)
        {
            var folder = await _folderRepository.GetFolderById(id);
            if (folder is null) return NotFound();

            if (folderDto.Name != "string")
            folder.Name = folderDto.Name;

            await _folderRepository.UpdateFolderById(id, folder);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFolder(int id)
        {
            var folder = await _folderRepository.GetFolderById(id);
            if (folder is null) return NotFound();
            await _folderRepository.DeleteFolderById(id);
            return NoContent();
        }

    }
}

