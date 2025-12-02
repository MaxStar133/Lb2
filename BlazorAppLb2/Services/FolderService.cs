using BlazorAppLb3.DTOs;
using Lb2.DataBase.Models;


namespace BlazorAppLb3.Services
{
    public class FolderService
    {
        private readonly HttpClient _http;

        public FolderService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<FolderDto>> GetFolders()
            => await _http.GetFromJsonAsync<List<FolderDto>>("api/Folder");

        public async Task<FolderDto?> GetFolder(int id)
            => await _http.GetFromJsonAsync<FolderDto>($"api/Folder/{id}");

        public async Task<bool> AddFolder(FolderDto folder)
        {
            var response = await _http.PostAsJsonAsync("api/Folder", folder);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateFolder(int id, FolderDto folder)
        {
            var response = await _http.PutAsJsonAsync($"api/Folder/{id}", folder);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteFolder(int id)
        {
            var response = await _http.DeleteAsync($"api/Folder/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}