namespace CoreRepository.Interfaces
{
    public interface IContentValidator
    {
        /// <summary>
        /// Validates whether the provided string content matches the specific format (JSON/XML).
        /// </summary>
        /// <param name="content">The string content to validate.</param>
        /// <returns>True if valid, otherwise False.</returns>
        bool IsValid(string content);
    }
}