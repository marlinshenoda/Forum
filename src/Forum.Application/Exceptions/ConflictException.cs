
namespace Forum.Application.Exceptions
{
    /// <summary>
    /// Exception thrown when a resource conflict is detected, such as a duplicate name
    /// </summary>
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message) { }
    }
}
