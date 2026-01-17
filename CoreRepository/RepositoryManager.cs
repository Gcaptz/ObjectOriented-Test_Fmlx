using System;
using System.Collections.Generic;
using CoreRepository.Enums;
using CoreRepository.Implementation;
using CoreRepository.Interfaces;

namespace CoreRepository
{
    public class RepositoryManager
    {
        private IRepositoryStore? _storage;
        private Dictionary<ItemType, IContentValidator> _validatorMap;
        
        private bool _isInitialized = false;
        private readonly object _initLock = new object();

        public RepositoryManager()
        {
            _validatorMap = new Dictionary<ItemType, IContentValidator>
            {
                { ItemType.JSON, new JsonValidator() },
                { ItemType.XML, new XmlValidator() }
                // Support more item content data type
            };
        }


        public void Initialize()
        {
            // Double-Check Locking Pattern
            if (!_isInitialized)
            {
                lock (_initLock)
                {
                    if (!_isInitialized)
                    {
                        _storage = new InMemoryStore();
                        
                        _isInitialized = true;
                    }
                }
            }
        }


        public void Register(string itemName, string itemContent, int itemType)
        {
            EnsureInitialized();
            if (string.IsNullOrWhiteSpace(itemName)) throw new ArgumentException("Item name cannot be empty.");
            if (string.IsNullOrWhiteSpace(itemContent)) throw new ArgumentException("Content cannot be empty.");

            if (!Enum.IsDefined(typeof(ItemType), itemType))
            {
                throw new ArgumentException($"Invalid item type: {itemType}. Supported: 1 (JSON), 2 (XML).");
            }
            var typeEnum = (ItemType)itemType;

            if (_validatorMap.TryGetValue(typeEnum, out var validator))
            {
                if (!validator.IsValid(itemContent))
                {
                    throw new ArgumentException($"The content provided is not a valid {typeEnum} format.");
                }
            }
            else
            {
                throw new NotSupportedException($"No validator found for type {typeEnum}");
            }

            _storage!.Add(itemName, itemContent, typeEnum);
        }


        public string? Retrieve(string itemName)
        {
            EnsureInitialized();

            return _storage!.GetContent(itemName);
        }


        public int GetType(string itemName)
        {
            EnsureInitialized();

            var type = _storage!.GetType(itemName);
            
            if (type.HasValue)
            {
                return (int)type.Value;
            }
            
            throw new KeyNotFoundException($"Item '{itemName}' not found.");
        }


        public void Deregister(string itemName)
        {
            EnsureInitialized();
            _storage!.Remove(itemName);
        }

        // Helper for ensure initialization
        private void EnsureInitialized()
        {
            if (!_isInitialized || _storage == null)
            {
                throw new InvalidOperationException("Repository is not initialized. Please call Initialize() first.");
            }
        }
    }
}