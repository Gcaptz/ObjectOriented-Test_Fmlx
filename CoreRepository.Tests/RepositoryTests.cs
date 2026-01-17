using System;
using Xunit;
using CoreRepository;
using System.Collections.Generic;

namespace CoreRepository.Tests
{
    public class RepositoryManagerTests
    {
        // Fresh instance for each test
        private readonly RepositoryManager _repository;

        public RepositoryManagerTests()
        {
            _repository = new RepositoryManager();
        }

        // --- GROUP 1: Initialization Tests ---

        [Fact]
        public void Register_WhenNotInitialized_ShouldThrowException()
        {
            // Arrange

            // Act & Assert
            var ex = Assert.Throws<InvalidOperationException>(() => 
                _repository.Register("item1", "{}", 1));
            
            Assert.Contains("not initialized", ex.Message);
        }

        [Fact]
        public void Initialize_ShouldAllowSubsequentCalls()
        {
            // Act
            _repository.Initialize();
            
            // Assert
            var exception = Record.Exception(() => _repository.Register("test", "{}", 1));
            Assert.Null(exception);
        }

        // --- GROUP 2: Registration & Validation Tests ---

        [Fact]
        public void Register_ValidJson_ShouldSucceed()
        {
            // Arrange
            _repository.Initialize();
            string validJson = "{\"name\": \"Formulatrix\"}";

            // Act
            _repository.Register("itemJson", validJson, 1); // 1 = JSON

            // Assert
            string? result = _repository.Retrieve("itemJson");
            Assert.Equal(validJson, result);
        }

        [Fact]
        public void Register_InvalidJson_ShouldThrowArgumentException()
        {
            // Arrange
            _repository.Initialize();
            string invalidJson = "{ name: 'NoQuotes' }"; 

            // Act & Assert
            Assert.Throws<ArgumentException>(() => 
                _repository.Register("badJson", invalidJson, 1));
        }

        [Fact]
        public void Register_ValidXml_ShouldSucceed()
        {
            // Arrange
            _repository.Initialize();
            string validXml = "<root><name>Data</name></root>";

            // Act
            _repository.Register("itemXml", validXml, 2);

            // Assert
            string? result = _repository.Retrieve("itemXml");
            Assert.Equal(validXml, result);
        }

        [Fact]
        public void Register_InvalidXml_ShouldThrowArgumentException()
        {
            // Arrange
            _repository.Initialize();
            string badXml = "<root>Forgetting Closing Tag"; 

            // Act & Assert
            Assert.Throws<ArgumentException>(() => 
                _repository.Register("badXml", badXml, 2));
        }

        [Fact]
        public void Register_DuplicateItemName_ShouldThrowInvalidOperationException()
        {
            // Arrange
            _repository.Initialize();
            _repository.Register("duplicate", "{}", 1);

            // Act & Assert
            var ex = Assert.Throws<InvalidOperationException>(() => 
                _repository.Register("duplicate", "<xml></xml>", 2));

            Assert.Contains("already exists", ex.Message);
        }

        // --- GROUP 3: Retrieval & Type Tests ---

        [Fact]
        public void Retrieve_NonExistentItem_ShouldReturnNull()
        {
            // Arrange
            _repository.Initialize();

            // Act
            string? result = _repository.Retrieve("ghostItem");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetType_ExistingItem_ShouldReturnCorrectType()
        {
            // Arrange
            _repository.Initialize();
            _repository.Register("jsonItem", "{}", 1);
            _repository.Register("xmlItem", "<x></x>", 2);

            // Act
            int type1 = _repository.GetType("jsonItem");
            int type2 = _repository.GetType("xmlItem");

            // Assert
            Assert.Equal(1, type1);
            Assert.Equal(2, type2);
        }

        [Fact]
        public void GetType_NonExistentItem_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            _repository.Initialize();

            // Act & Assert
            Assert.Throws<KeyNotFoundException>(() => 
                _repository.GetType("ghostItem"));
        }

        // --- GROUP 4: Deregister Tests ---

        [Fact]
        public void Deregister_ExistingItem_ShouldRemoveItem()
        {
            // Arrange
            _repository.Initialize();
            _repository.Register("toDelete", "{}", 1);

            // Act
            _repository.Deregister("toDelete");

            // Assert
            var result = _repository.Retrieve("toDelete");
            Assert.Null(result);

            Assert.Throws<KeyNotFoundException>(() => _repository.GetType("toDelete"));
        }

        // --- GROUP 5: ADVANCED CONCURRENCY TESTS (ASYNC FIXED) ---

        [Fact]
        public async Task Register_ConcurrencyTest_1000ItemsParallel_ShouldStoreAllSafely()
        {
            // 1. Arrange
            _repository.Initialize();
            int numberOfThreads = 1000;
            var tasks = new List<Task>();

            // 2. Act
            for (int i = 0; i < numberOfThreads; i++)
            {
                int index = i;
                tasks.Add(Task.Run(() => 
                {
                    _repository.Register($"item_{index}", "{}", 1);
                }));
            }

            await Task.WhenAll(tasks);

            // 3. Assert
            for (int i = 0; i < numberOfThreads; i++)
            {
                var item = _repository.Retrieve($"item_{i}");
                Assert.NotNull(item);
            }
        }

        [Fact]
        public async Task Initialize_ConcurrencyTest_CalledByMultipleThreads_ShouldRunOnce()
        {
            // 1. Arrange
            var repo = new RepositoryManager();
            int numberOfThreads = 50;
            var tasks = new List<Task>();
            
            // 2. Act
            for (int i = 0; i < numberOfThreads; i++)
            {
                tasks.Add(Task.Run(() => 
                {
                    repo.Initialize(); 
                }));
            }

            var exception = await Record.ExceptionAsync(() => Task.WhenAll(tasks));

            // 3. Assert
            Assert.Null(exception);
            
            repo.Register("test", "{}", 1);
            Assert.NotNull(repo.Retrieve("test"));
        }
    }
}