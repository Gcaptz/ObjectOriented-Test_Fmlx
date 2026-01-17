using CoreRepository.Enums;

namespace CoreRepository.Interfaces
{
    public interface IRepositoryStore
    {
        /// <summary>
        /// Adds a new item to the storage.
        /// </summary>
        void Add(string itemName, string itemContent, ItemType type);

        /// <summary>
        /// Retrieves content by item name. Should return null if not found.
        /// </summary>
        string? GetContent(string itemName);

        /// <summary>
        /// Retrieves item type by item name. Should throw exception or return null if not found.
        /// </summary>
        ItemType? GetType(string itemName);

        /// <summary>
        /// Removes an item from storage.
        /// </summary>
        void Remove(string itemName);

        /// <summary>
        /// Checks if an item already exists.
        /// </summary>
        bool Exists(string itemName);
    }
}