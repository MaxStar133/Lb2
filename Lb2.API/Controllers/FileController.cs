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
       public async Task<ActionResult<List<FileDto>>> GetAllFiles()
        {
            var files = await _fileRepository.GetAllFiles();

            if (files == null || files.Count == 0)
                return NotFound();

            var fileDtos = files.Select(f => new FileDto
            {
                Id = f.Id,
                Name = f.Name,
                Size = f.Size,
                FolderName = f.Folder?.Name ?? ""
            }).ToList();

            return Ok(fileDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FileDto>> GetFileById(int id)
        {
            var file = await _fileRepository.GetFileById(id);
            FileDto fileDto = new()
            {
                Id = file.Id,
                Name = file.Name,
                Size = file.Size,
                FolderName = file.Folder?.Name ?? ""
            };


            if (file == null) return NotFound();
            return Ok(fileDto);
        }

        [HttpPost]
        public async Task<IActionResult> PostFile(FileDto fileDto)
        {

            DataBase.Models.File file = new()
            {
                Name = fileDto.Name,
                Size = fileDto.Size,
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
                Name = fileDto.Name,
                Size = fileDto.Size,
                FolderId = await _folderRepository.GetIdByName(fileDto.FolderName),
            };
            await _fileRepository.UpdateFileById(id, file);
            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchFile(int id, FileDto fileDto)
        {
            var file = await _fileRepository.GetFileById(id);
            if (file is null) return NotFound();
            if (fileDto.Name != "string") file.Name = fileDto.Name;

            if (fileDto.Size != 0) file.Size = fileDto.Size;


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
