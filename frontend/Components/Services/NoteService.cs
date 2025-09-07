using System.Net.Http.Json;
using FocusNest.Components.Models;
using FocusNest.Components.Services;

namespace FocusNest.Components.Services
{
    public class NoteService
    {
        private readonly AuthenticatedHttpClient _httpClient;

        public NoteService(AuthenticatedHttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<NoteList>> GetNotesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/notes");
                if (response.IsSuccessStatusCode)
                {
                    var notes = await response.Content.ReadFromJsonAsync<List<NoteList>>();
                    return notes ?? new List<NoteList>();
                }
                return new List<NoteList>();
            }
            catch
            {
                return new List<NoteList>();
            }
        }

        public async Task<Note?> GetNoteAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/notes/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Note>();
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<Note?> CreateNoteAsync(CreateNoteRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/notes", request);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Note>();
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> UpdateNoteAsync(int id, UpdateNoteRequest request)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"/api/notes/{id}", request);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteNoteAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/notes/{id}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> TogglePinAsync(int id)
        {
            try
            {
                var response = await _httpClient.PatchAsync($"/api/notes/{id}/pin", null);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<NoteList>> SearchNotesAsync(string query)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/notes/search?query={Uri.EscapeDataString(query)}");
                if (response.IsSuccessStatusCode)
                {
                    var notes = await response.Content.ReadFromJsonAsync<List<NoteList>>();
                    return notes ?? new List<NoteList>();
                }
                return new List<NoteList>();
            }
            catch
            {
                return new List<NoteList>();
            }
        }
    }
}
