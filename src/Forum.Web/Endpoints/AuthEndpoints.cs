using Forum.Application.Interfaces;
using Forum.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Forum.Web.Endpoints
{
    /// <summary>
    /// Provides extension methods for mapping authentication and user profile endpoints to a web application.
    /// Includes endpoints for user registration, login, retrieving the current user's profile, and
    /// updating profile information. Endpoints are grouped under '/forum.web/auth' and tagged as 'Auth'.
    /// </summary>
    public static class AuthEndpoints
    {
        /// <summary>
        /// Maps authentication and user profile endpoints to the specified web application, including registration,
        /// login, profile retrieval, and profile update routes.
        /// </summary>
        /// <param name="app">The WebApplication built in Program.cs.</param>
        public static void MapAuthEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/forum.web/auth").WithTags("Auth");

            // POST
            // Creates a new user account and assigns the "User" default role.
            group.MapPost("/register", async (RegisterRequest request, UserManager<ApplicationUser> userManager) =>
            {
                if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                {
                    return Results.BadRequest(new ProblemDetails
                    {
                        Title = "invalid fields",
                        Detail = "Email and password are required.",
                        Status = 400
                    });
                }

                var user = new ApplicationUser
                {
                    UserName = request.UserName,
                    Email = request.Email,
                    CreatedAt = DateTime.UtcNow,
                    LastSeen = DateTime.UtcNow,

                };

                var result = await userManager.CreateAsync(user, request.Password);

                if (!result.Succeeded)
                {
                    var duplicateCodes = new[] { "DuplicateEmail", "DuplicateUserName" };
                    var isConflict = result.Errors.Any(e => duplicateCodes.Contains(e.Code));

                    return Results.Problem(new ProblemDetails
                    {
                        Title = isConflict ? "Conflict" : "Registration failed",
                        Detail = string.Join(", ", result.Errors.Select(e => e.Description)),
                        Status = isConflict ? 409 : 400
                    });
                }

                await userManager.AddToRoleAsync(user, "User");

                return Results.Ok(new { user.Id, user.UserName, user.Email });
            });

            // POST
            // Authenticates with email + password and returns a signe JWT
            group.MapPost("/login", async (LoginRequest request,
                UserManager<ApplicationUser> userManager, IJwtService tokenService) =>
            {
                var user = await userManager.FindByEmailAsync(request.Email);

                if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
                {
                    return Results.Problem(new ProblemDetails
                    {
                        Title = "Login failed",
                        Detail = "Invalid email or password.",
                        Status = 401
                    });
                }

                user.LastSeen = DateTime.UtcNow;
                await userManager.UpdateAsync(user);

                var roles = await userManager.GetRolesAsync(user);

                var token = await tokenService.CreateAsync
                (
                    user.Id,
                    user.Email ?? "",
                    user.UserName ?? "",
                    roles
                );

                return Results.Ok(new LoginResponse
                (
                    token,
                    user.Id,
                    user.UserName ?? "",
                    user.Email ?? "",
                    roles.ToList())
                );
            });

            // GET
            // Returns the currently authenticated user's profile
            group.MapGet("/me", async (ClaimsPrincipal principal, 
                UserManager<ApplicationUser> userManager) =>
            {
                var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);

                if (userId is null) return Results.Unauthorized();

                var user = await userManager.FindByIdAsync(userId);
                if (user is null) return Results.Unauthorized();

                return Results.Ok(new
                {
                    user.Id,
                    user.UserName,
                    user.Email,
                    user.CreatedAt,
                    user.LastSeen,
                    Roles = await userManager.GetRolesAsync(user)
                });
            }).RequireAuthorization();

            // PUT
            // Updates the authenticated user's username and/or email.
            group.MapPut("/profile", async (UpdateProfileRequest request, ClaimsPrincipal principal, 
                UserManager<ApplicationUser> userManager) =>
            {             
                var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId is null) return Results.Unauthorized();

                var user = await userManager.FindByIdAsync(userId);
                if (user is null) return Results.Unauthorized();

                
                user.UserName = request.UserName;
                user.Email = request.Email;

                var result = await userManager.UpdateAsync(user);

                return result.Succeeded
                    ? Results.Ok(new { user.Id, user.UserName, user.Email })
                    : Results.BadRequest(new ProblemDetails
                    {
                        Title = "Update failed",
                        Detail = string.Join(", ", result.Errors.Select(e => e.Description)),
                        Status = 400
                    });
            }).RequireAuthorization();
        }
    }

    /// <summary>
    /// DTO for POST /forum.web/auth/register
    /// All three fields are required; validation is done inside the handler.
    /// </summary>
    /// <param name="UserName"> Chosen display name for the forum. </param>
    /// <param name="Email"> Email address (must be unique across all users). </param>
    /// <param name="Password"> Plain-text password; hased by Identity before storage. </param>
    public record RegisterRequest(string UserName, string Email, string Password);

    /// <summary>
    /// DTO for POST /forum.web/auth/login. 
    /// </summary>
    /// <param name="Email"> The user's registered email address</param>
    /// <param name="Password"> The user's password </param>
    public record LoginRequest(string Email, string Password);
    
    /// <summary>
    /// DTO for POST /forum.web/auth/login
    /// Contains everything the UI needs to establish a session
    /// </summary>
    /// <param name="Token"> The signed JWT Bearer token. </param>
    /// <param name="Id"> The user's Guid primary key </param>
    /// <param name="UserName"> Display name shown in the UI </param>
    /// <param name="Email"> The user's email address. </param>
    /// <param name="Roles"> List of roles </param>
    public record LoginResponse(string Token, Guid Id, string UserName, string Email, List<string> Roles);

    /// <summary>
    /// DTO for PUT /forum.web/auth/profile
    /// Request to update a user's profile information.
    /// </summary>
    /// <param name="UserName"> The new user name. </param>
    /// <param name="Email"> The new email address. </param>
    public record UpdateProfileRequest(string UserName, string Email);
}
