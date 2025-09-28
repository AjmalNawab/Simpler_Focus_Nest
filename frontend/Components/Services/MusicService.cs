using FocusNest.Components.Models;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Forms;

namespace FocusNest.Components.Services
{
    public class MusicService
    {
        private readonly AuthenticatedHttpClient _httpClient;

        public MusicService(AuthenticatedHttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public event Action<List<Song>>? SongsChanged;
        public event Action<Song?>? CurrentSongChanged;
        public event Action<bool>? PlayStateChanged;

        public async Task<List<Song>> GetSongsAsync(int page = 1, int pageSize = 20)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<Song>>($"api/music/songs?page={page}&pageSize={pageSize}");
                if (response != null)
                {
                    SongsChanged?.Invoke(response);
                    return response;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading songs: {ex.Message}");
            }

            return new List<Song>();
        }

        public async Task<SearchSongsResponse> SearchSongsAsync(string? query = null, string? genre = null, string? artist = null, int page = 1, int pageSize = 20)
        {
            try
            {
                var url = $"api/music/songs/search?page={page}&pageSize={pageSize}";
                var queryParams = new List<string>();
                
                if (!string.IsNullOrEmpty(query))
                    queryParams.Add($"query={Uri.EscapeDataString(query)}");
                
                if (!string.IsNullOrEmpty(genre))
                    queryParams.Add($"genre={Uri.EscapeDataString(genre)}");
                
                if (!string.IsNullOrEmpty(artist))
                    queryParams.Add($"artist={Uri.EscapeDataString(artist)}");
                
                if (queryParams.Any())
                    url += "&" + string.Join("&", queryParams);

                var response = await _httpClient.GetFromJsonAsync<SearchSongsResponse>(url);
                if (response != null)
                {
                    SongsChanged?.Invoke(response.Songs);
                    return response;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching songs: {ex.Message}");
            }

            return new SearchSongsResponse();
        }

        public async Task<Song?> GetSongAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<Song>($"api/music/songs/{id}");
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading song: {ex.Message}");
            }

            return null;
        }

        public async Task<Song?> UploadSongAsync(CreateSongRequest request, IBrowserFile file)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                
                // Add song metadata
                content.Add(new StringContent(request.Title), "Title");
                content.Add(new StringContent(request.Artist), "Artist");
                content.Add(new StringContent(request.Genre), "Genre");
                
                // Add file
                var fileContent = new StreamContent(file.OpenReadStream(maxAllowedSize: 50 * 1024 * 1024)); // 50MB max
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
                content.Add(fileContent, "file", file.Name);

                var response = await _httpClient.PostAsync("api/music/songs/upload", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var song = await response.Content.ReadFromJsonAsync<Song>();
                    if (song != null)
                    {
                        SongsChanged?.Invoke(new List<Song> { song });
                        return song;
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Upload failed: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading song: {ex.Message}");
            }

            return null;
        }

        public async Task<bool> UpdateSongAsync(int id, UpdateSongRequest request)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/music/songs/{id}", request);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating song: {ex.Message}");
            }

            return false;
        }

        public async Task<bool> DeleteSongAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/music/songs/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting song: {ex.Message}");
            }

            return false;
        }

        public async Task<List<string>> GetGenresAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<string>>("api/music/genres");
                return response ?? new List<string>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading genres: {ex.Message}");
            }

            return new List<string>();
        }

        public string GetSongStreamUrl(int songId)
        {
            return $"/api/music/songs/{songId}/stream";
        }

        public void NotifyCurrentSongChanged(Song? song)
        {
            CurrentSongChanged?.Invoke(song);
        }

        public void NotifyPlayStateChanged(bool isPlaying)
        {
            PlayStateChanged?.Invoke(isPlaying);
        }

        public async Task<List<ExternalSong>> SearchExternalMusicAsync(string query, int maxResults = 10)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<YouTubeSearchResponse>($"api/music/youtube/search?query={Uri.EscapeDataString(query)}&maxResults={maxResults}");
                if (response?.Videos != null)
                {
                    return response.Videos.Select(video => new ExternalSong
                    {
                        VideoId = video.VideoId,
                        Title = video.Title,
                        ChannelTitle = video.ChannelTitle,
                        ThumbnailUrl = video.ThumbnailUrl,
                        Duration = video.Duration,
                        Description = video.Description,
                        PublishedAt = video.PublishedAt
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching external music: {ex.Message}");
            }

            return new List<ExternalSong>();
        }
    }

    // YouTube API Response Models
    public class YouTubeSearchResponse
    {
        public List<YouTubeVideo> Videos { get; set; } = new();
        public int TotalResults { get; set; }
    }

    public class YouTubeVideo
    {
        public string VideoId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string ChannelTitle { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime PublishedAt { get; set; }
    }
}
