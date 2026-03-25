using Forum.Domain.Entities;
using System.Net.Http.Headers;

namespace Forum.Application.Interfaces;

/// <summary>
/// Repository interface for Category entities
/// </summary>
public interface ICategoryRepository : IRepository<Category> 
{
    /// <summary>
    /// Checks if a category with the given name already exists
    /// </summary>
    /// <param name="name">The category name to check</param>
    /// <param name="ct">Cancellation token</param>
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);
}