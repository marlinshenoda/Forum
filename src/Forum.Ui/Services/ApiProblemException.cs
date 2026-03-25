using System.Text.Json;

namespace Forum.Ui.Services
{
    /// <summary>
    /// Custom exception used to represent API errors returned from the backend.
    /// It reads ProblemDetails responses and converts them into a readable exception message.
    /// </summary>
    public class ApiProblemException : Exception
    {

        // HTTP status code returned by the API
        public int Status { get; init; }

        // Creates a new API exception with message and status code
        public ApiProblemException(string message, int status = 0) : base(message)
        {
            Status = status;
        }

        /// <summary>
        /// Creates an ApiProblemException by reading the HTTP response.
        /// Attempts to parse ProblemDetails JSON returned by the API.
        /// </summary>
        public static async Task<ApiProblemException> FromResponseAsync(HttpResponseMessage response)
        {
            
            var status = (int)response.StatusCode;

            try
            {
                // Read response body
                var json = await response.Content.ReadAsStringAsync();


                // Build readable error message
                var pd = JsonSerializer.Deserialize<ProblemDetailsDto>(
                    json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                // Build readable error message
                var msg = (pd?.Title ?? "Error") +
                          (pd?.Detail is null ? "" : $": {pd.Detail}");

                return new ApiProblemException(msg, status);
            }
            catch
            {

                // Fallback if response cannot be parsed
                return new ApiProblemException($"Request failed with status {status}", status);
            }
        }

        // Internal DTO used to read ProblemDetails from the API response
        private record ProblemDetailsDto(string? Title, string? Detail, int? Status);
    }
}
