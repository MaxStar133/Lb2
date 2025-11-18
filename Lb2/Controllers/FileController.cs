using Microsoft.AspNetCore.Mvc;
using Lb2.DataBase.Repositories;
using Lb2.DataBase.Models;
using Lb2.API.DTOs;


namespace Lb2.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController(FileRepository fileRepository, FolderRepository folderRepository) : Controller
    {
        private readonly FileRepository _fileRepository = fileRepository;

        private readonly FolderRepository _folderRepository = folderRepository;

        [HttpGet]
       public async Task<ActionResult<List<DataBase.Models.File>>> GetAllFiles()
        {
            var files = await _fileRepository.GetAllFiles();

            if (files == null) return NotFound();
            return Ok(files);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<List<DataBase.Models.File>>> GetFileById(int id)
        {
            var file = await _fileRepository.GetFileById(id);

            if (file == null) return NotFound();
            return Ok(file);
        }

        [HttpPost]
        public async Task<IActionResult> PostFile(FileDto fileDto)
        {

            DataBase.Models.File file = new()
            {
                Id = fileDto.Id,
                Name = fileDto.Name,
                FolderId = await _folderRepository.GetIdByName(fileDto.FolderName)
            };
            await _fileRepository.PostFile(file);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutFile(int id, FileDto fileDto)
        {
            if (id != fileDto.Id) BadRequest();

            var fileIsNull = await _fileRepository.GetFileById(id);
            if (fileIsNull is null) return NotFound();

            DataBase.Models.File file = new()
            {
                Id = fileDto.Id,
                Name = fileDto.Name,
                FolderId = await _folderRepository.GetIdByName(fileDto.FolderName)
            };
            await _fileRepository.UpdateFileById(id, file);
            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchFile(int id, string newName)
        {
            var file = await _fileRepository.GetFileById(id);
            if (file is null) return NotFound();

            file.Name = newName;
            
            await _fileRepository.UpdateFileById(id, file);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFile(int id)
        {
            var file = await _fileRepository.GetFileById(id);
            if ( file is null) return NotFound();
            await _fileRepository.DeleteFileById(id);
            return NoContent();
        }

    }
}
