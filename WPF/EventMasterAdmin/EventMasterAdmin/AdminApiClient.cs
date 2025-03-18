using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using EventMasterAdmin;
using EventMasterAdmin.Models;
using Newtonsoft.Json;
using Wpf.Ui.Controls;

namespace EventMasterAdmin
{
    public class AdminApiClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly AuthApiClient _authClient;
        private readonly MainWindow _window;

        public AdminApiClient(string baseUrl, AuthApiClient authClient = null)
        {
            _baseUrl = baseUrl;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            _window = (MainWindow)Application.Current.MainWindow!;

            // Use provided auth client or create a new one
            _authClient = authClient ?? new AuthApiClient(baseUrl);
        }

        #region Base Methods

        // Add JWT cookie to request
        private HttpRequestMessage? AddRefreshTokenCookie(HttpRequestMessage request)
        {
            string? refreshToken = TokenStorage.GetRefreshToken();
            if (!string.IsNullOrEmpty(refreshToken))
            {
                request.Headers.Add("Cookie", $"jwt={refreshToken}");
            }
            else
                return null;
            return request;
        }

        // Base GET method with authentication
        public async Task<T> GetAsync<T>(string endpoint)
        {
            // Get a valid access token (will refresh if needed)
            string accessToken = await _authClient.GetValidAccessTokenAsync();
            if (string.IsNullOrEmpty(accessToken))
            {
                throw new UnauthorizedAccessException("Unable to obtain a valid access token.");
            }

            var request = new HttpRequestMessage(HttpMethod.Get, new Uri($"{_baseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}"));
            // Add refresh token cookie
            request = AddRefreshTokenCookie(request) ?? request;

            // Add access token as Bearer token
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            // Send request
            using (var response = await _httpClient.SendAsync(request))
            {
                // Read response
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Status code: {(int)response.StatusCode}, Response: {responseContent}");
                }

                return JsonConvert.DeserializeObject<T>(responseContent);
            }
        }

        // Base POST method with authentication
        public async Task<T> PostAsync<T>(string endpoint, object data = null)
        {
            // Get a valid access token (will refresh if needed)
            string accessToken = await _authClient.GetValidAccessTokenAsync();
            if (string.IsNullOrEmpty(accessToken))
            {
                throw new UnauthorizedAccessException("Unable to obtain a valid access token.");
            }

            var request = new HttpRequestMessage(HttpMethod.Post, new Uri($"{_baseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}"));
            // Add refresh token cookie
            request = AddRefreshTokenCookie(request) ?? request;

            // Add access token as Bearer token
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            // Add request body if provided
            if (data != null)
            {
                string jsonContent = JsonConvert.SerializeObject(data);
                request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            }

            // Send request
            using (var response = await _httpClient.SendAsync(request))
            {
                // Read response
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Status code: {(int)response.StatusCode}, Response: {responseContent}");
                }

                return JsonConvert.DeserializeObject<T>(responseContent);
            }
        }

        // Base PATCH method with authentication
        public async Task<T> PatchAsync<T>(string endpoint, object data = null)
        {
            // Get a valid access token (will refresh if needed)
            string accessToken = await _authClient.GetValidAccessTokenAsync();
            if (string.IsNullOrEmpty(accessToken))
            {
                throw new UnauthorizedAccessException("Unable to obtain a valid access token.");
            }
            var request = new HttpRequestMessage(HttpMethod.Patch, new Uri($"{_baseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}"));
            // Add refresh token cookie
            request = AddRefreshTokenCookie(request) ?? request;
            // Add access token as Bearer token
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            // Add request body if provided
            if (data != null)
            {
                string jsonContent = JsonConvert.SerializeObject(data);
                request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            }
            // Send request
            using (var response = await _httpClient.SendAsync(request))
            {
                // Read response
                var responseContent = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Status code: {(int)response.StatusCode}, Response: {responseContent}");
                }
                return JsonConvert.DeserializeObject<T>(responseContent);
            }
        }

        // Base PUT method with authentication
        public async Task<T> PutAsync<T>(string endpoint, object data = null)
        {
            // Get a valid access token (will refresh if needed)
            string accessToken = await _authClient.GetValidAccessTokenAsync();
            if (string.IsNullOrEmpty(accessToken))
            {
                throw new UnauthorizedAccessException("Unable to obtain a valid access token.");
            }
            var request = new HttpRequestMessage(HttpMethod.Put, new Uri($"{_baseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}"));
            // Add refresh token cookie
            request = AddRefreshTokenCookie(request) ?? request;
            // Add access token as Bearer token
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            if (data != null)
            {
                string jsonContent = JsonConvert.SerializeObject(data);
                request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            }
            // Send request
            using (var response = await _httpClient.SendAsync(request))
            {
                // Read response
                var responseContent = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Status code: {(int)response.StatusCode}, Response: {responseContent}");
                }
                return JsonConvert.DeserializeObject<T>(responseContent);
            }
        }

        // Base DELETE method with authentication
        public async Task<T> DeleteAsync<T>(string endpoint, object data = null)
        {
            // Get a valid access token (will refresh if needed)
            string accessToken = await _authClient.GetValidAccessTokenAsync();
            if (string.IsNullOrEmpty(accessToken))
            {
                throw new UnauthorizedAccessException("Unable to obtain a valid access token.");
            }

            var request = new HttpRequestMessage(HttpMethod.Delete, new Uri($"{_baseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}"));
            // Add refresh token cookie
            request = AddRefreshTokenCookie(request) ?? request;

            // Add access token as Bearer token
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            if (data != null) {
                string jsonContent = JsonConvert.SerializeObject(data);
                request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            }

            // Send request
            using (var response = await _httpClient.SendAsync(request))
            {
                // Read response
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Status code: {(int)response.StatusCode}, Response: {responseContent}");
                }

                return JsonConvert.DeserializeObject<T>(responseContent);
            }
        }

        #endregion

        #region Admin API Methods

        // Track activity for admin operations
        private async Task TrackAdminActivity()
        {
            try
            {
                // Use the data from the prompt
                var activityData = new
                {
                    timestamp = "2025-03-13 16:47:48", // From your provided timestamp
                    userLogin = "palocziimi",  // From your provided user login
                    filePath = "AdminController.cs",
                    sourceUrl = "https://github.com/palocziimi/pdf-copilot-generator/blob/main/AdminController.cs",
                    repository = "palocziimi/pdf-copilot-generator",
                    commitId = "c0bebc46ca6f0fce035392833bc92f5f43053402"
                };

                // Get access token for activity tracking
                string accessToken = await _authClient.GetValidAccessTokenAsync();
                if (!string.IsNullOrEmpty(accessToken))
                {
                    // Use the auth client to post the activity data
                    //await _authClient.PostAsync<object>("api/activity/track", activityData, true);
                }
            }
            catch (Exception ex)
            {
                // Log but don't throw - activity tracking shouldn't break functionality
                Console.WriteLine($"Error tracking activity: {ex.Message}");
            }
        }

        // GET api/admin/users - Get all users
        public async Task<UsersListResponse> GetUsersAsync()
        {
            try
            {
                // Track admin activity
                await TrackAdminActivity();

                var response = await GetAsync<UsersListResponse>("api/admin/users");
                Log.WriteLog([_window.User.Email, "Success", $"{response.Users.Count}"], LogType.GetUsers);
                return response;
            }
            catch (Exception ex)
            {
                Log.WriteLog([_window.User.Email, "Error"], LogType.GetUsers);
                Console.WriteLine($"Error getting users: {ex.Message}");
                throw;
            }
        }

        // GET api/admin/user/{id} - Get specific user
        public async Task<UserDetailResponse> GetUserAsync(string userId)
        {
            try
            {
                // Track admin activity
                await TrackAdminActivity();

                // Call API
                var response = await GetAsync<UserDetailResponse>($"api/admin/user/{userId}");
                Log.WriteLog([_window.User.Email, "Success", userId], LogType.GetUser);
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting user: {ex.Message}");
                Log.WriteLog([_window.User.Email, "Error", userId], LogType.GetUser);
                throw;
            }
        }

        // GET api/admin/user/{id}/events - Get user events
        public async Task<UserEventListResponse> GetUserEventsAsync(string userId)
        {
            try
            {
                // Track admin activity
                await TrackAdminActivity();
                // Call API
                var response = await GetAsync<UserEventListResponse>($"api/admin/user/{userId}/events");
                Log.WriteLog([_window.User.Email, "Success", userId, $"{response.Events.Count}"], LogType.GetUserEvents);
                return response;
            }
            catch (Exception ex)
            {
                Log.WriteLog([_window.User.Email, "Error", userId, "-1"], LogType.GetUserEvents);
                Console.WriteLine($"Error getting user events: {ex.Message}");
                throw;
            }
        }

        // DELETE api/admin/user/{id} - Delete user
        public async Task<BaseResponse> DeleteUserAsync(string userId)
        {
            try
            {
                // Track admin activity
                await TrackAdminActivity();

                // Call API
                var response = await DeleteAsync<BaseResponse>($"api/admin/user/{userId}");
                Log.WriteLog([_window.User?.Email, "Success", userId], LogType.DeleteUser);
                return response;
            }
            catch (Exception ex)
            {
                Log.WriteLog([_window.User?.Email, "Error", userId], LogType.DeleteUser);
                Console.WriteLine($"Error deleting user: {ex.Message}");
                throw;
            }
        }

        // POST api/admin/user/{id}/restore - Restore deleted user
        public async Task<BaseResponse> RestoreUserAsync(string userId)
        {
            try
            {
                // Track admin activity
                await TrackAdminActivity();

                // Call API
                var response = await PostAsync<BaseResponse>($"api/admin/user/{userId}/restore", null);
                Log.WriteLog([_window.User?.Email, "Success", userId], LogType.RestoreUser);
                return response;
            }
            catch (Exception ex)
            {
                Log.WriteLog([_window.User?.Email, "Error", userId], LogType.RestoreUser);
                Console.WriteLine($"Error restoring user: {ex.Message}");
                throw;
            }
        }

        // GET api/admin/roles - Get user roles
        public async Task<RoleListResponse> GetRolesAsync()
        {
            try
            {
                // Track admin activity
                await TrackAdminActivity();
                // Call API
                var response = await GetAsync<RoleListResponse>("api/admin/roles");
                Log.WriteLog([_window.User?.Email, "Success", $"{response.Roles.Count}"], LogType.GetRoles);
                return response;
            }
            catch (Exception ex)
            {
                Log.WriteLog([_window.User?.Email, "Error", "-1"], LogType.GetRoles);
                Console.WriteLine($"Error getting user roles: {ex.Message}");
                throw;
            }
        }

        // POST api/admin/user/{id}/change-role - Change role of the user
        public async Task<BaseResponse> ChangeUserRole(string userId, string role)
        {
            try
            {
                // Track admin activity
                await TrackAdminActivity();

                // Call API - Note: the role is sent as a string directly in the body
                var response = await PostAsync<BaseResponse>($"api/admin/user/{userId}/change-role", role);
                Log.WriteLog([_window.User?.Email, "Success", userId, role], LogType.ChangeUserRole);
                return response;
            }
            catch (Exception ex)
            {
                Log.WriteLog([_window.User?.Email, "Error", userId, role], LogType.ChangeUserRole);
                Console.WriteLine($"Error adding role: {ex.Message}");
                throw;
            }
        }

        // GET api/user/event-types - Get all event types
        public async Task<EventTypeListResponse> GetEventTypesAsync()
        {
            try
            {
                // Track admin activity
                await TrackAdminActivity();
                // Call API
                var response = await GetAsync<EventTypeListResponse>("api/user/event-types");
                Log.WriteLog([_window.User?.Email, "Success", $"{response.EventTypes.Count}"], LogType.GetEventTypes);
                return response;
            }
            catch (Exception ex)
            {
                Log.WriteLog([_window.User?.Email, "Error", "-1"], LogType.GetEventTypes);
                Console.WriteLine($"Error getting event types: {ex.Message}");
                throw;
            }
        }

        // POST api/admin/event-type/add - Add new event type
        public async Task<BaseResponse> AddEventTypeAsync(string name)
        {
            try
            {
                // Track admin activity
                await TrackAdminActivity();
                // Call API
                var response = await PostAsync<BaseResponse>("api/admin/event-type/add", name);
                Log.WriteLog([_window.User?.Email, "Success", name], LogType.AddEventType);
                return response;
            }
            catch (Exception ex)
            {
                Log.WriteLog([_window.User?.Email, "Error", name], LogType.AddEventType);
                Console.WriteLine($"Error adding event type: {ex.Message}");
                throw;
            }
        }

        // PATCH api/admin/event-type/{id}/modify - Modify event type
        public async Task<BaseResponse> ModifyEventTypeAsync(EventType eventType, string name)
        {
            try
            {
                // Track admin activity
                await TrackAdminActivity();
                // Call API
                var response = await PatchAsync<BaseResponse>($"api/admin/event-type/{eventType.Id}/modify", name);
                Log.WriteLog([_window.User?.Email, "Success", $"{eventType.Name}", name], LogType.ModifyEventType);
                return response;
            }
            catch (Exception ex)
            {
                Log.WriteLog([_window.User?.Email, "Error", $"{eventType.Name}", name], LogType.ModifyEventType);
                Console.WriteLine($"Error modifying event type: {ex.Message}");
                throw;
            }
        }

        // DELETE api/admin/event-type/{id} - Remove event type
        public async Task<BaseResponse> RemoveEventTypeAsync(EventType eventType, string? replacement)
        {
            try
            {
                // Track admin activity
                await TrackAdminActivity();
                // Call API
                var response = await DeleteAsync<BaseResponse>($"api/admin/event-type/{eventType.Id}", replacement);
                Log.WriteLog([_window.User?.Email, "Success", eventType.Name, replacement], LogType.RemoveEventType);
                return response;
            }
            catch (Exception ex)
            {
                Log.WriteLog([_window.User?.Email, "Error", eventType.Name, replacement], LogType.RemoveEventType);
                Console.WriteLine($"Error removing event type: {ex.Message}");
                throw;
            }
        }

        // PUT api/admin/user/{id}/coupons - Update user coupons
        public async Task<BaseResponse> UpdateUserCouponsAsync(string userId, List<CouponDto> coupons)
        {
            try
            {
                // Track admin activity
                await TrackAdminActivity();
                // Call API
                var response = await PutAsync<BaseResponse>($"api/admin/user/{userId}/coupons", coupons);
                Log.WriteLog([_window.User?.Email, "Success", userId, $"{coupons.Count}"], LogType.UpdateUserCoupons);
                return response;
            }
            catch (Exception ex)
            {
                Log.WriteLog([_window.User?.Email, "Error", userId, $"{coupons.Count}"], LogType.UpdateUserCoupons);
                Console.WriteLine($"Error updating user coupons: {ex.Message}");
                throw;
            }
        }

        #endregion

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }

    public class UsersListResponse : BaseResponse
    {
        [JsonProperty("users")]
        public List<UserWithDetails> Users { get; set; }
    }

    public class UserEventListResponse : BaseResponse
    {
        [JsonProperty("events")]
        public List<object> Events { get; set; }
    }

    public class EventTypeListResponse : BaseResponse
    {
        [JsonProperty("eventTypes")]
        public List<EventType> EventTypes { get; set; }
    }

    public class RoleListResponse : BaseResponse
    {
        [JsonProperty("roles")]
        public List<Role> Roles { get; set; }
    }

    public class Role
    {
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class UserWithDetails
    {
        [JsonProperty("userData")]
        public UserProfile UserData { get; set; }

        [JsonProperty("coupons")]
        public List<Coupon> Coupons { get; set; }

        [JsonProperty("organizerData")]
        public OrganizerData OrganizerData { get; set; }

        [JsonProperty("roles")]
        public List<string> Roles { get; set; }
    }

    public class UserDetailResponse : BaseResponse
    {
        [JsonProperty("user")]
        public UserWithDetailsExtended User { get; set; }
    }

    public class UserWithDetailsExtended
    {
        [JsonProperty("user")]
        public UserProfile User { get; set; }

        [JsonProperty("coupons")]
        public List<Coupon> Coupons { get; set; }

        [JsonProperty("organizerData")]
        public OrganizerData OrganizerData { get; set; }

        [JsonProperty("roles")]
        public List<string> Roles { get; set; }
    }

    public class Coupon
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("value")]
        public int Value { get; set; }

        [JsonProperty("clientId")]
        public string ClientId { get; set; }
    }

    public class CouponListResponse : BaseResponse
    {
        [JsonProperty("coupons")]
        public List<Coupon> Coupons { get; set; }
    }

    // Request models for Admin API
    public class CouponDto
    {
        [Required]
        public string Name { get; set; }

        public int? Value { get; set; }
    }
}