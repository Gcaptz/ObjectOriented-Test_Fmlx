using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using CoreRepository.Enums;
using CoreRepository.Interfaces;

namespace CoreRepository.Implementation
{
    public class InMemoryStore : IRepositoryStore
    {
        // Key: string (ItemName)
        // Value: StoredItem (Content + Type)
        private readonly ConcurrentDictionary<string, StoredItem> _storage;

        public InMemoryStore()
        {
            _storage = new ConcurrentDictionary<string, StoredItem>();
        }

        public void Add(string itemName, string itemContent, ItemType type)
        {
            var newItem = new StoredItem(itemContent, type);
            bool isSuccess = _storage.TryAdd(itemName, newItem);

            if (!isSuccess)
            {
                throw new InvalidOperationException($"Item with name '{itemName}' already exists.");
            }
        }

        public string? GetContent(string itemName)
        {
            if (_storage.TryGetValue(itemName, out StoredItem? item))
            {
                return item?.Content;
            }
            return null;
        }

        public ItemType? GetType(string itemName)
        {
            if (_storage.TryGetValue(itemName, out StoredItem? item))
            {
                return item?.Type;
            }
            return null;
        }

        public void Remove(string itemName)
        {
            _storage.TryRemove(itemName, out _);
        }

        public bool Exists(string itemName)
        {
            return _storage.ContainsKey(itemName);
        }
        private record StoredItem(string Content, ItemType Type);
    }
}