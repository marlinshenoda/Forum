using Forum.Application.Features.Category.DTOs;
using Forum.Application.Features.Comment.DTOs;
using Forum.Application.Features.DisccussionThread.DTOs;
using Forum.Application.Features.Post.DTOs;
using System.Net;


namespace Forum.Ui.Services
{
    /// <summary>
    /// Client service responsible for communicating with the Forum Web API
    /// </summary>
    public class ForumApiClient(HttpClient http)
    {
        // Category API operations (CRUD)
        public async Task<List<CategoryDto>> GetCategoriesAsync()
            => await http.GetFromJsonAsync<List<CategoryDto>>("/forum.web/categories") ?? [];

        public async Task<CategoryDto?> GetCategoryAsync(Guid id)
            => await http.GetFromJsonAsync<CategoryDto>($"/forum.web/categories/{id}");

        public async Task<Guid> CreateCategoryAsync(string name, string description)
        {
            
            var response = await http.PostAsJsonAsync("/forum.web/categories", new { name, description });

            await EnsureSuccessAsync(response);

            var result = await response.Content.ReadFromJsonAsync<IdResponse>();
            return result?.Id ?? Guid.Empty;
        }

        public async Task UpdateCategoryAsync(Guid id, string name, string description)
        {

            var response = await http.PutAsJsonAsync($"/forum.web/categories/{id}",
                new { categoryId = id, name, description });
            await EnsureSuccessAsync(response);
        }

        public async Task DeleteCategoryAsync(Guid id)
        {
            var response = await http.DeleteAsync($"/forum.web/categories/{id}");
            await EnsureSuccessAsync(response);
        }

        // Thread API operations
        public async Task<List<DiscussionThreadDto>> GetThreadsAsync(Guid? categoryId = null)
        {
            var url = categoryId.HasValue ? $"/forum.web/threads?categoryId={categoryId}" : "/forum.web/threads";
            return await http.GetFromJsonAsync<List<DiscussionThreadDto>>(url) ?? [];
        }

        public async Task<DiscussionThreadDto?> GetThreadAsync(Guid id)
            => await http.GetFromJsonAsync<DiscussionThreadDto>($"/forum.web/threads/{id}");


        public async Task<Guid> CreateThreadAsync(string title, Guid categoryId, Guid userId)
        {
            var response = await http.PostAsJsonAsync("/forum.web/threads",
                new { title, categoryId, userId });
            await EnsureSuccessAsync(response);
            var result = await response.Content.ReadFromJsonAsync<IdResponse>();
            return result?.Id ?? Guid.Empty;
        }

        public async Task UpdateThreadAsync(Guid id, string title, int status)
        {
            var response = await http.PutAsJsonAsync($"/forum.web/threads/{id}", new { title, status });
            await EnsureSuccessAsync(response);
        }

        public async Task DeleteThreadAsync(Guid id)
        {
            var response = await http.DeleteAsync($"/forum.web/threads/{id}");
            await EnsureSuccessAsync(response);
        }

        // Post API operations
        public async Task<List<PostDto>> GetPostsAsync(Guid threadId)
            => await http.GetFromJsonAsync<List<PostDto>>($"/forum.web/posts?threadId={threadId}") ?? [];
        public async Task<List<PostDto>> GetPostsByUserAsync(Guid userId)
        {
            return await http.GetFromJsonAsync<List<PostDto>>
                ($"/forum.web/posts/user/{userId}") ?? [];
        }
        public async Task<Guid> CreatePostAsync(string content, Guid threadId, Guid userId)
        {
            var response = await http.PostAsJsonAsync("/forum.web/posts",
                new { content, threadId, userId });
            await EnsureSuccessAsync(response);
            var result = await response.Content.ReadFromJsonAsync<IdResponse>();
            return result?.Id ?? Guid.Empty;
        }

        public async Task UpdatePostAsync(Guid id, string content)
        {
            var response = await http.PutAsJsonAsync($"/forum.web/posts/{id}", new { content });
            await EnsureSuccessAsync(response);
        }
        public async Task DeletePostAsync(Guid id)
        {
            var response = await http.DeleteAsync($"/forum.web/posts/{id}");
            await EnsureSuccessAsync(response);
        }

        public async Task VotePostAsync(Guid postId, int value)
        {
            var response = await http.PostAsJsonAsync($"/forum.web/posts/{postId}/vote", new { value });
            await EnsureSuccessAsync(response);
        }
       
        public async Task<List<CommentDto>> GetCommentsAsync(Guid? postId = null)
        {
            var url = postId.HasValue ? $"/forum.web/comments?postId={postId}" : "/forum.web/comments";
            return await http.GetFromJsonAsync<List<CommentDto>>(url) ?? [];
        }
        public async Task<Guid> CreateCommentAsync(
            string content,
            Guid postId,
            Guid userId,
            Guid? parentCommentId = null)
        {
            var response = await http.PostAsJsonAsync("/forum.web/comments",
                new { content, postId, userId, parentCommentId });
            await EnsureSuccessAsync(response);
            var result = await response.Content.ReadFromJsonAsync<IdResponse>();
            return result?.Id ?? Guid.Empty;
        }

        public async Task UpdateCommentAsync(Guid id, string content)
        {
            var response = await http.PutAsJsonAsync($"/forum.web/comments/{id}", new { content });
            await EnsureSuccessAsync(response);
        }

        public async Task DeleteCommentAsync(Guid id)
        {
            var response = await http.DeleteAsync($"/forum.web/comments/{id}");
            await EnsureSuccessAsync(response);
        }

        // Authentication and user profile
        public async Task<AuthResponse?> RegisterAsync(string userName, string email, string password)
        {
            var response = await http.PostAsJsonAsync("/forum.web/auth/register",
                new { userName, email, password });

            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }

        public async Task<LoginResponse?> LoginAsync(string email, string password)
        {
            var response = await http.PostAsJsonAsync("/forum.web/auth/login",
                new { email, password });

            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<LoginResponse>();
        }

        public async Task<UserProfile?> GetProfileAsync()
        {
            try
            {
                return await http.GetFromJsonAsync<UserProfile>("/forum.web/auth/me");
            }
            catch
            {
               
                return null;
            }
        }

        public async Task<bool> UpdateProfileAsync(string userName, string email)
        {
            var response = await http.PutAsJsonAsync("/forum.web/auth/profile",
                new { userName, email });
            return response.IsSuccessStatusCode;
        }

        // Admin user management
        public async Task<List<AdminUserDto>> GetAllUsersAsync()
            => await http.GetFromJsonAsync<List<AdminUserDto>>("/forum.web/admin/users") ?? [];

        public async Task AssignRoleAsync(Guid userId, string roleName, bool add = true)
        {
            await http.PutAsJsonAsync($"/forum.web/admin/users/{userId}/role",
                new { roleName, add });
        }
        public async Task DeleteUserAsync(Guid userId)
        {
            await http.DeleteAsync($"/forum.web/admin/users/{userId}");
        }
        /// <summary>
        /// Ensures the API response was successful.
        /// Throws a custom exception for authentication, authorization,
        /// or other API errors.
        /// </summary>
        private static async Task EnsureSuccessAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode) return;

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                throw new ApiProblemException("Not authenticated. Please log in.", 401);

            if (response.StatusCode == HttpStatusCode.Forbidden)
                throw new ApiProblemException("You don't have permission for this action.", 403);


            throw await ApiProblemException.FromResponseAsync(response);
        }
    }
    // API response models
    public record IdResponse(Guid Id);

    public record AuthResponse(Guid Id, string UserName, string Email);

    public record LoginResponse(string Token, Guid Id, string UserName, string Email, List<string> Roles);


    public record UserProfile(
        Guid Id,
        string UserName,
        string Email,
        DateTime CreatedAt,
        DateTime LastSeen,
        List<string> Roles);

    public record AdminUserDto(
        Guid Id, 
        string UserName,
        string Email,
        DateTime CreatedAt,
        DateTime LastSeen,
        List<string> Roles);
}
