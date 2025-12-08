using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Lb2.DataBase.Repositories
{
    public class FileRepository(ApplicationContext dbContext)
    {
        private readonly ApplicationContext _dbContext = dbContext;

        public async Task<List<Models.File>> GetAllFiles() => await _dbContext.Files.Include(f => f.Folder).ToListAsync();

        public async Task<Models.File?> GetFileById(int id) => await _dbContext.Files.Include(f => f.Folder).FirstOrDefaultAsync(f => f.Id == id);

        public async Task PostFile(Models.File file)
        {
            await _dbContext.Files.AddAsync(file);
            await _dbContext.SaveChangesAsync();
        }
        public async Task UpdateFileById(int id, Models.File file)
        {
            file.Id = id;
                var existingFile = await _dbContext.Files
                 .FirstOrDefaultAsync(f => f.Id == file.Id);
                if (existingFile != null)
                {
                    _dbContext.Entry(existingFile).CurrentValues.SetValues(file);
                    await _dbContext.SaveChangesAsync();
                }
            }
        public async Task DeleteFileById(int id)
        {
            var file = await _dbContext.Files.FirstOrDefaultAsync(f => f.Id == id);
            if (file != null)
            {
                _dbContext.Files.Remove(file);
                await _dbContext.SaveChangesAsync();
            }


        }
    }
}
