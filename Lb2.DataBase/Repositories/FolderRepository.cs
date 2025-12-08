using Microsoft.EntityFrameworkCore;

namespace Lb2.DataBase.Repositories
{
    public class FolderRepository(ApplicationContext dbContext)
    {
        private readonly ApplicationContext _dbContext = dbContext;


        public async Task<List<Models.Folder>> GetAllFolders() => await _dbContext.Folders.Include(f => f.Files).ToListAsync();

        public async Task<int> GetIdByName(string name)
        {
            var folder = await _dbContext.Folders.FirstOrDefaultAsync(f => f.Name == name);
            if (folder != null) return folder.Id;
            return 0;

        }

        public async Task<Models.Folder?> GetFolderById(int id) => await _dbContext.Folders.Include(f => f.Files).FirstOrDefaultAsync(f => f.Id == id);

        public async Task PostFolder(Models.Folder folder)
        {
            await _dbContext.Folders.AddAsync(folder);
            await _dbContext.SaveChangesAsync();
        }
        public async Task UpdateFolderById(int id, Models.Folder folder)
        {
            folder.Id = id;
            var existingFolder = await _dbContext.Folders
             .FirstOrDefaultAsync(f => f.Id == folder.Id);
            if (existingFolder != null)
            {
                _dbContext.Entry(existingFolder).CurrentValues.SetValues(folder);
                await _dbContext.SaveChangesAsync();
            }
        }
        public async Task DeleteFolderById(int id)
        {
            var folder = await _dbContext.Folders.FirstOrDefaultAsync(f => f.Id == id);
            if (folder != null)
            {
                _dbContext.Folders.Remove(folder);
                await _dbContext.SaveChangesAsync();
            }


        }
    }
}
