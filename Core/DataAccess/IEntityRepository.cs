using Core.DataAccess.Query.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Core.DataAccess
{
    /// <summary>
    /// Generic repository pattern interface.
    /// Provides database CRUD operations and advanced querying capabilities.
    /// </summary>
    /// <typeparam name="TEntity">The entity type to be managed by the repository. Must have class and new() constraints.</typeparam>
    /// <remarks>
    /// This interface defines the basic implementation of the Repository pattern.
    /// All data access layer classes should implement this interface.
    /// Its generic structure eliminates the need to write separate repositories for each entity.
    /// </remarks>
    public interface IEntityRepository<TEntity> where TEntity : class, new() 
    {
        /// <summary>
        /// Retrieves a single entity based on the specified filter and include expressions.
        /// </summary>
        /// <param name="filter">Lambda expression that determines the WHERE condition</param>
        /// <param name="includes">Navigation property selectors for eager loading</param>
        /// <returns>
        /// The first entity matching the condition or null if not found.
        /// Returns Task&lt;TEntity?&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// Uses FirstOrDefaultAsync. Returns the first record if multiple records match.
        /// The includes parameter can be used to load related data.
        /// </remarks>
        /// <example>
        /// <code>
        /// var product = await productRepository.GetAsync(
        ///     filter: p => p.Id == 1,
        ///     includes: p => p.Category, p => p.Supplier
        /// );
        /// </code>
        /// </example>
        Task<TEntity?> GetAsync(
                            Expression<Func<TEntity, bool>> filter,
                            params Expression<Func<TEntity, object>>[] includes
                        );

        /// <summary>
        /// Retrieves a single entity using QueryConfig configuration.
        /// This method should be used for advanced querying features (sorting, pagination, etc.).
        /// </summary>
        /// <param name="config">QueryConfig object containing the query configuration</param>
        /// <returns>
        /// The first entity matching the condition or null if not found.
        /// Returns Task&lt;TEntity?&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// This method uses QueryConfig for complex queries.
        /// Supports sorting, filtering, include, and pagination features.
        /// </remarks>
        /// <example>
        /// <code>
        /// var config = new QueryConfig&lt;Product&gt;
        /// {
        ///     Filter = p => p.IsActive,
        ///     OrderBy = new List&lt;(Expression&lt;Func&lt;Product, object&gt;&gt;, bool)&gt;
        ///     {
        ///         (p => p.Price, descending: true)
        ///     }
        /// };
        /// var product = await productRepository.GetAsync(config);
        /// </code>
        /// </example>
        Task<TEntity?> GetAsync(QueryConfig<TEntity> config);

        /// <summary>
        /// Retrieves all entities based on the specified filter and include expressions.
        /// </summary>
        /// <param name="filter">Lambda expression that determines the WHERE condition. If null, all records are retrieved.</param>
        /// <param name="includes">Navigation property selectors for eager loading</param>
        /// <returns>
        /// List of entities matching the condition. Returns an empty list if no records found.
        /// Returns Task&lt;List&lt;TEntity&gt;&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// The filter parameter can be null, in which case all records are retrieved.
        /// Should be used carefully for large datasets.
        /// </remarks>
        /// <example>
        /// <code>
        /// // Get all active products with their categories
        /// var products = await productRepository.GetAllAsync(
        ///     filter: p => p.IsActive,
        ///     includes: p => p.Category
        /// );
        /// </code>
        /// </example>
        Task<List<TEntity>> GetAllAsync(
                            Expression<Func<TEntity, bool>> filter = null,
                            params Expression<Func<TEntity, object>>[] includes
                        );

        /// <summary>
        /// Retrieves all entities using QueryConfig configuration.
        /// This method should be used for advanced querying features.
        /// </summary>
        /// <param name="config">QueryConfig object containing the query configuration</param>
        /// <returns>
        /// List of entities matching the condition. Returns an empty list if no records found.
        /// Returns Task&lt;List&lt;TEntity&gt;&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// Ideal for using pagination, sorting, and filtering features together.
        /// </remarks>
        /// <example>
        /// <code>
        /// var config = new QueryConfig&lt;Product&gt;
        /// {
        ///     Filter = p => p.Price > 100,
        ///     OrderBy = new List&lt;(Expression&lt;Func&lt;Product, object&gt;&gt;, bool)&gt;
        ///     {
        ///         (p => p.CreatedDate, descending: true)
        ///     },
        ///     Skip = 0,
        ///     Take = 10
        /// };
        /// var products = await productRepository.GetAllAsync(config);
        /// </code>
        /// </example>
        Task<List<TEntity>> GetAllAsync(QueryConfig<TEntity> config);

        /// <summary>
        /// Returns the count of records matching the specified filter.
        /// </summary>
        /// <param name="filter">Lambda expression that determines the WHERE condition. If null, all records are counted.</param>
        /// <returns>
        /// Number of records matching the condition.
        /// Returns Task&lt;int&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// Executes a COUNT(*) query at the database level, which is performant.
        /// Can be used to get the total record count for pagination.
        /// </remarks>
        /// <example>
        /// <code>
        /// var totalProducts = await productRepository.CountAsync();
        /// var activeProducts = await productRepository.CountAsync(p => p.IsActive);
        /// </code>
        /// </example>
        Task<int> CountAsync(Expression<Func<TEntity, bool>>? filter = null);

        /// <summary>
        /// Checks whether at least one record matching the specified predicate exists.
        /// </summary>
        /// <param name="predicate">Lambda expression that determines the condition to check</param>
        /// <returns>
        /// True if at least one record exists, false otherwise.
        /// Returns Task&lt;bool&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// Executes an EXISTS query at the database level, which is performant.
        /// This method should be used instead of Count() > 0 for existence checks.
        /// </remarks>
        /// <example>
        /// <code>
        /// var exists = await productRepository.AnyAsync(p => p.Name == "Test Product");
        /// if (!exists)
        /// {
        ///     // Add product if it doesn't exist
        /// }
        /// </code>
        /// </example>
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate);

        /// <summary>
        /// Checks whether all records match the specified predicate.
        /// </summary>
        /// <param name="predicate">Lambda expression that determines the condition to check</param>
        /// <returns>
        /// True if all records match the condition (or if no records exist), false otherwise.
        /// Returns Task&lt;bool&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// Executes a query at the database level to check if any record does NOT match the condition.
        /// Returns true for empty result sets (mathematical convention: all elements of an empty set satisfy any predicate).
        /// This method is logically equivalent to: !AnyAsync(x => !predicate(x))
        /// Uses Entity Framework Core's AllAsync method for optimal performance.
        /// </remarks>
        /// <example>
        /// <code>
        /// // Check if all products are active
        /// var allActive = await productRepository.AllAsync(p => p.IsActive);
        /// 
        /// // Check if all products have valid prices
        /// var allValidPrices = await productRepository.AllAsync(p => p.Price > 0);
        /// 
        /// // Check if all orders are confirmed
        /// var allConfirmed = await orderRepository.AllAsync(o => o.Status == OrderStatus.Confirmed);
        /// </code>
        /// </example>
        Task<bool> AllAsync(Expression<Func<TEntity, bool>> predicate);

        /// <summary>
        /// Adds a new entity to the database.
        /// </summary>
        /// <param name="entity">Entity object to be added</param>
        /// <returns>
        /// The added entity (with auto-generated fields like ID) if successful, null otherwise.
        /// Returns Task&lt;TEntity?&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// SaveChanges is called automatically.
        /// Identity/Auto-increment fields are populated automatically.
        /// </remarks>
        /// <example>
        /// <code>
        /// var newProduct = new Product { Name = "New Product", Price = 99.99m };
        /// var addedProduct = await productRepository.AddAsync(newProduct);
        /// if (addedProduct != null)
        /// {
        ///     Console.WriteLine($"Product added with ID: {addedProduct.Id}");
        /// }
        /// </code>
        /// </example>
        Task<TEntity?> AddAsync(TEntity entity);

        /// <summary>
        /// Updates an existing entity.
        /// </summary>
        /// <param name="entity">Entity object to be updated. Primary key value must be populated.</param>
        /// <returns>
        /// True if update is successful, false otherwise.
        /// Returns Task&lt;bool&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// SaveChanges is called automatically.
        /// The record matching the entity's primary key value is updated.
        /// All properties are updated (partial update requires a special approach).
        /// </remarks>
        /// <example>
        /// <code>
        /// var product = await productRepository.GetAsync(p => p.Id == 1);
        /// product.Price = 149.99m;
        /// var success = await productRepository.UpdateAsync(product);
        /// </code>
        /// </example>
        Task<bool> UpdateAsync(TEntity entity);

        /// <summary>
        /// Deletes the entity with the specified ID.
        /// </summary>
        /// <param name="id">Primary key value of the entity to be deleted</param>
        /// <returns>
        /// True if deletion is successful, false if record not found or error occurs.
        /// Returns Task&lt;bool&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// SaveChanges is called automatically.
        /// The record is first found from the database, then deleted.
        /// Returns false if record is not found.
        /// </remarks>
        /// <example>
        /// <code>
        /// var success = await productRepository.DeleteAsync(1);
        /// if (success)
        /// {
        ///     Console.WriteLine("Product deleted successfully");
        /// }
        /// </code>
        /// </example>
        Task<bool> DeleteAsync(object id);
    }
}
