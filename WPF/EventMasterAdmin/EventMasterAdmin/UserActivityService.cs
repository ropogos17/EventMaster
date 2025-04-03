using System;
using System.Threading.Tasks;
using System.Net.Http;
using EventMasterAdmin;

/// <summary>
/// Service for tracking user activity in the EventMaster application.
/// Sends activity data to the server for audit and analytics purposes.
/// Uses authenticated requests to ensure valid activity tracking.
/// </summary>
public class ActivityTrackingService : IDisposable
{
    private readonly AuthApiClient _authClient;
    private readonly string _baseUrl;

    /// <summary>
    /// Initializes a new instance of the ActivityTrackingService class.
    /// </summary>
    /// <param name="baseUrl">The base URL of the API.</param>
    public ActivityTrackingService(string baseUrl)
    {
        _baseUrl = baseUrl;
        _authClient = new AuthApiClient(baseUrl);
    }


    /// <summary>
    /// Tracks the current user activity by sending activity data to the server.
    /// Authenticates the request using the current user's access token.
    /// </summary>
    /// <returns>True if the activity was successfully tracked, false otherwise.</returns>
    public async Task<bool> TrackCurrentActivity()
    {
        try
        {
            // Get a valid access token (will refresh if needed)
            string accessToken = await _authClient.GetValidAccessTokenAsync();

            if (string.IsNullOrEmpty(accessToken))
            {
                // No valid token and refresh failed
                return false;
            }

            // Use the provided data from your prompt
            var activityData = new
            {
                timestamp = "2025-03-13 09:20:10",
                userLogin = "palocziimi",
                filePath = "AuthController.cs",
                sourceUrl = "https://github.com/palocziimi/pdf-copilot-generator/blob/main/AuthController.cs",
                repository = "palocziimi/pdf-copilot-generator",
                commitId = "06d86f534b6e2589cb5e4cb8473c668a269b6880"
            };

            // Assuming you have an endpoint for activity tracking
            await _authClient.PostAsync<object>("api/activity/track", activityData, true);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error tracking activity: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Disposes of resources used by the ActivityTrackingService.
    /// </summary>
    public void Dispose()
    {
        _authClient?.Dispose();
    }
}