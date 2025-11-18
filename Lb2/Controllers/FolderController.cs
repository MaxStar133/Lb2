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
        public async Task<ActionResult<List<DataBase.Models.Folder>>> GetAllFolders()
        {
            var Folders = await _folderRepository.GetAllFolders();

            if (Folders == null) return NotFound();
            return Ok(Folders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<List<DataBase.Models.Folder>>> GetFolderById(int id)
        {
            var Folder = await _folderRepository.GetFolderById(id);

            if (Folder == null) return NotFound();
            return Ok(Folder);
        }

        [HttpPost]
        public async Task<IActionResult> PostFolder(FolderDto folderDto)
        {
            Folder folder = new()
            {
                Id = folderDto.Id,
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
        public async Task<IActionResult> PatchFolder(int id, string newName)
        {
            var folder = await _folderRepository.GetFolderById(id);
            if (folder is null) return NotFound();

            folder.Name = newName;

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

