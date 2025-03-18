using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Windows;

namespace EventMasterAdmin
{
    public class AuthApiClient : IDisposable
    {
        private HttpClient _httpClient;
        private readonly string _baseUrl;
        private string _currentAccessToken;
        private DateTime _tokenExpiration = DateTime.MinValue;
        private readonly Uri _baseUri;
        private MainWindow _window;

        public AuthApiClient(string baseUrl)
        {
            _baseUrl = baseUrl;
            _baseUri = new Uri(baseUrl);
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            _window = (MainWindow)Application.Current.MainWindow!;
        }

        #region Base Methods

        // Add refresh token as a cookie
        private HttpClient? AddRefreshTokenCookie(HttpClient request)
        {
            string? refreshToken = TokenStorage.GetRefreshToken();
            if (!string.IsNullOrEmpty(refreshToken))
            {
                CookieContainer cookieContainer = new CookieContainer();
                cookieContainer.Add(new Cookie()
                {
                    Name = "jwt",
                    Value = refreshToken,
                    Domain = _baseUri.Host,
                    Path = "/",
                    HttpOnly = true,
                    Secure = true,
                    Expires = DateTime.Now.AddDays(1)
                });

                request = new HttpClient(new HttpClientHandler
                {
                    CookieContainer = cookieContainer
                });
            }
            else
                return null;
            return request;
        }

        // Extract refresh token from response 
        private void ExtractAndSaveRefreshTokenFromResponse(HttpResponseMessage response)
        {
            if (response.Headers.TryGetValues("Set-Cookie", out var cookieValues))
            {
                foreach (var cookieHeader in cookieValues)
                {
                    // Simple parsing to extract the jwt cookie value
                    //MessageBox.Show(cookieHeader);
                    if (cookieHeader.StartsWith("jwt="))
                    {
                        string refreshToken = cookieHeader.Split(';')[0].Substring(4);
                        TokenStorage.SaveRefreshToken(refreshToken);
                        break;
                    }
                }
            }
        }

        // Base POST method that handles cookies and authentication
        public async Task<T> PostAsync<T>(string endpoint, object data, bool useAccessToken = false, bool useRefreshToken = false)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, new Uri($"{_baseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}"));
            // Add refresh token cookie if we have one
            _httpClient = AddRefreshTokenCookie(_httpClient) ?? _httpClient;
            if (useRefreshToken && request == null)
            {
                throw new InvalidDataException("Refresh token is missing.");
            }

            // Add access token as Bearer token if needed
            if (useAccessToken && !string.IsNullOrEmpty(_currentAccessToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _currentAccessToken);
            }

            // Add request body
            if (data != null)
            {
                string jsonContent = JsonConvert.SerializeObject(data);
                request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            }

            // Send request
            using (var response = await _httpClient.SendAsync(request))
            {
                // Check for refresh token in response and save it
                ExtractAndSaveRefreshTokenFromResponse(response);

                // Read and process the response
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Status code: {(int)response.StatusCode}, Response: {responseContent}");
                }

                return JsonConvert.DeserializeObject<T>(responseContent);
            }
        }

        // Base GET method that handles cookies and authentication
        public async Task<T> GetAsync<T>(string endpoint)
        {
            // Get a valid access token (will refresh if needed)
            if (string.IsNullOrEmpty(_currentAccessToken))
            {
                _currentAccessToken = await GetValidAccessTokenAsync();
            }

            if (string.IsNullOrEmpty(_currentAccessToken))
            {
                throw new UnauthorizedAccessException("Access token is missing or expired.");
            }

            var request = new HttpRequestMessage(HttpMethod.Get, new Uri($"{_baseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}"));
            // Add refresh token cookie
            _httpClient = AddRefreshTokenCookie(_httpClient) ?? _httpClient;

            // Add access token as Bearer token
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _currentAccessToken);

            // Send request
            using (var response = await _httpClient.SendAsync(request))
            {
                // Read and process the response
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Status code: {(int)response.StatusCode}, Response: {responseContent}");
                }

                return JsonConvert.DeserializeObject<T>(responseContent);
            }
        }

        #endregion

        #region Auth API Methods

        // Login endpoint - POST api/auth/login
        public async Task<LoginResponse> LoginAsync(string email, string password)
        {
            var loginData = new LoginDto
            {
                Email = email,
                Password = password
            };

            LoginResponse? response = null;
            try
            {
                response = await PostAsync<LoginResponse>("api/auth/login", loginData);
            }
            catch (Exception)
            {
                Log.WriteLog([email, "Error"], LogType.Login);
                throw;
            }

            if (!string.IsNullOrEmpty(response.AccessToken))
            {
                _currentAccessToken = response.AccessToken;
                // Set estimated expiration (typically 1 hour for JWT)
                _tokenExpiration = DateTime.Now.AddHours(1);
            }
            Log.WriteLog([email, "Success"], LogType.Login);

            return response;
        }

        // Logout endpoint - POST api/auth/logout
        public async Task<LogoutResponse> LogoutAsync()
        {
            if (TokenStorage.GetRefreshToken() == null)
            {
                Log.WriteLog([_window.User.Email, "Error"], LogType.Logout);
                throw new InvalidDataException("Refresh token is missing.");
            }
            LogoutResponse response = new();
            try
            {
                response = await PostAsync<LogoutResponse>("api/auth/logout", null, false, true);
                Log.WriteLog([_window.User?.Email ?? "-", "Success"], LogType.Logout);
                return response;
            }
            catch (Exception ex)
            {
                Log.WriteLog([_window.User?.Email ?? "-", "Error"], LogType.Logout);
                throw new UnauthorizedAccessException("Failed to log out.", ex);
            }
            finally
            {
                // Clear tokens on successful logout
                _currentAccessToken = null;
                _tokenExpiration = DateTime.MinValue;
                TokenStorage.DeleteRefreshToken();
            }

        }

        // Refresh token endpoint - POST api/auth/refresh-token
        public async Task<RefreshTokenResponse?> RefreshTokenAsync()
        {
            string? refreshToken = TokenStorage.GetRefreshToken();
            if (refreshToken == null)
            {
                Log.WriteLog([_window.User?.Email ?? "-", "Error"], LogType.RefeshToken);
                throw new InvalidDataException("Refresh token is missing.");
            }
            try
            {
                var response = await PostAsync<RefreshTokenResponse>("api/auth/refresh-token", null, false, true);

                if (!string.IsNullOrEmpty(response.AccessToken))
                {
                    _currentAccessToken = response.AccessToken;
                    _tokenExpiration = DateTime.Now.AddHours(1);
                    Log.WriteLog([_window.User?.Email ?? "-", "Success"], LogType.RefeshToken);
                } else
                {
                    Log.WriteLog([_window.User?.Email ?? "-", "Error"], LogType.RefeshToken);
                }

                    return response;
            }
            catch (Exception ex)
            {
                Log.WriteLog([_window.User?.Email ?? "-", "Error"], LogType.RefeshToken);
                throw new UnauthorizedAccessException("Failed to refresh token.", ex);
            }
        }

        #endregion

        #region ProfileData

        // Getuser endpoint - GET api/user/profile

        public async Task<UserProfileResponse> GetUserProfileAsync()
        {
            try
            {
                var response = await GetAsync<UserProfileResponse>("api/user/profile");
                Log.WriteLog([response.User.Email, "Success"], LogType.GetUserProfile);
                return response;
            }
            catch (UnauthorizedAccessException)
            {
                // Token refresh failed, user needs to log in again
                Log.WriteLog([_window.User?.Email ?? "-", "Error"], LogType.GetUserProfile);
                throw;
            }
            catch (HttpRequestException ex)
            {
                Log.WriteLog([_window.User?.Email ?? "-", "Error"], LogType.GetUserProfile);
                Console.WriteLine($"Error getting user profile: {ex.Message}");
                throw;
            }
        }


        #endregion

        #region Helper Methods

        // Check if access token needs refreshing and refresh if needed
        public async Task<string> GetValidAccessTokenAsync()
        {
            // If token is expired or about to expire (within 5 minutes), refresh it
            if (string.IsNullOrEmpty(_currentAccessToken) || _tokenExpiration <= DateTime.Now.AddMinutes(5))
            {
                try
                {
                    var response = await RefreshTokenAsync();
                    return response?.AccessToken;
                }
                catch
                {
                    // If refresh fails, return null so caller knows to handle auth failure
                    return null;
                }
            }

            return _currentAccessToken;
        }

        #endregion

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }

    // DTOs to match the controller
    public class LoginDto
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }

    public class RegisterDto
    {
        [Required]
        public string Username { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Role { get; set; }
        [Required]
        [StringLength(20, MinimumLength = 6)]
        public string Password { get; set; }
    }

    // Response models
    public class BaseResponse
    {
        public string Type { get; set; }
        public string Message { get; set; }
    }

    public class LoginResponse : BaseResponse
    {
        public string AccessToken { get; set; }
    }

    public class RegisterResponse : BaseResponse
    {
        public string AccessToken { get; set; }
    }

    public class LogoutResponse : BaseResponse
    {
    }

    public class RefreshTokenResponse : BaseResponse
    {
        public string AccessToken { get; set; }
    }

    #region UserProfile

    // Models matching the server-side entities
    public class UserProfile
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("userName")]
        public string UserName { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("hasAvatar")]
        public bool HasAvatar { get; set; }

        [JsonProperty("lastPasswordChange")]
        public DateTime? LastPasswordChange { get; set; }
        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("isDeleted")]
        public bool IsDeleted { get; set; }
        [JsonProperty("isAuthenticated")]
        public bool IsAuthenticated { get; set; }
        [JsonProperty("coupons")]
        public List<Coupon> Coupons { get; set; }

        [JsonProperty("billing")]
        public BillingInfo Billing { get; set; }

        [JsonProperty("twoFA")]
        public TwoFactorAuth TwoFA { get; set; }

        [JsonProperty("organizer")]
        public OrganizerInfo Organizer { get; set; }
    }

    public class BillingInfo
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("zip")]
        public string Zip { get; set; }

        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    public class TwoFactorAuth
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("userId")]
        public string UserId { get; set; }

        [JsonProperty("isEnabled")]
        public bool IsEnabled { get; set; }
    }

    public class OrganizerInfo
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("userId")]
        public string UserId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }
    }

    public class UserProfileResponse : BaseResponse
    {
        [JsonProperty("user")]
        public UserProfile User { get; set; }

        [JsonProperty("organizerData")]
        public OrganizerData OrganizerData { get; set; }

        [JsonProperty("roles")]
        public List<string> Roles { get; set; }
    }

    public class OrganizerData
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }
    }

    #endregion
}