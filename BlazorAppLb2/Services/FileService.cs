using BlazorAppLb3.DTOs;
using Lb2.DataBase.Models;

namespace BlazorAppLb3.Services
{
    public class FileService
    {
        private readonly HttpClient _http;

        public FileService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<FileDto>> GetFiles()
            => await _http.GetFromJsonAsync<List<FileDto>>("api/File");

        public async Task<FileDto?> GetFile(int id)
            => await _http.GetFromJsonAsync<FileDto>($"api/File/{id}");

        public async Task<bool> AddFile(FileDto file)
        {
            var response = await _http.PostAsJsonAsync("api/File", file);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateFile(int id, FileDto file)
        {
            var response = await _http.PutAsJsonAsync($"api/File/{id}", file);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteFile(int id)
        {
            var response = await _http.DeleteAsync($"api/File/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
