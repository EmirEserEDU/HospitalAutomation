using Core.DataAccess.Query.Abstract;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Core.DataAccess.Query.Concrete
{
    /// <summary>
    /// Concrete implementation of the IDbQueryBuilder interface.
    /// Creates QueryConfig objects using the Builder pattern in a fluent and type-safe manner.
    /// </summary>
    /// <typeparam name="TEntity">The entity type to be queried. Must have class and new() constraints.</typeparam>
    /// <remarks>
    /// This class implements the Builder design pattern.
    /// Each method modifies the internal QueryConfig object and returns itself.
    /// This enables method chaining (fluent API) for a more readable configuration process.
    /// After all configurations are set, Build() method returns the final QueryConfig object.
    /// The builder automatically resets after Build() is called.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Complete usage example with dependency injection
    /// public class ProductService
    /// {
    ///     private readonly IProductRepository _productRepository;
    ///     private readonly IDbQueryBuilder&lt;Product&gt; _queryBuilder;
    ///     
    ///     public ProductService(
    ///         IProductRepository productRepository,
    ///         IDbQueryBuilder&lt;Product&gt; queryBuilder)
    ///     {
    ///         _productRepository = productRepository;
    ///         _queryBuilder = queryBuilder;
    ///     }
    ///     
    ///     public async Task&lt;List&lt;Product&gt;&gt; GetActiveProducts(int page, int pageSize)
    ///     {
    ///         _queryBuilder.Reset(); // Start fresh
    ///         
    ///         var query = _queryBuilder
    ///             .SetFilter(p => p.IsActive &amp;&amp; p.Stock > 0)
    ///             .SetIncludes(p => p.Category, p => p.Supplier)
    ///             .SetOrderBy((p => p.CreatedDate, true))
    ///             .SetSkip((page - 1) * pageSize)
    ///             .SetTake(pageSize)
    ///             .SetAsNoTracking(true)
    ///             .Build();
    ///         
    ///         return await _productRepository.GetAllAsync(query);
    ///     }
    /// }
    /// </code>
    /// </example>
    public class DbQueryBuilder<TEntity> : IDbQueryBuilder<TEntity> where TEntity : class, new()
    {
        /// <summary>
        /// Internal QueryConfig object being built.
        /// </summary>
        private QueryConfig<TEntity> _query = new QueryConfig<TEntity> { };

        /// <summary>
        /// Returns the configured QueryConfig object and resets the builder.
        /// </summary>
        /// <returns>
        /// The configured QueryConfig&lt;TEntity&gt; object ready to be used in repository methods.
        /// </returns>
        /// <remarks>
        /// This method should be called last in the method chain.
        /// After Build() is called, the builder is automatically reset to prevent configuration leakage.
        /// The returned object is a separate instance and won't be affected by subsequent builder operations.
        /// </remarks>
        /// <example>
        /// <code>
        /// // Building a simple query
        /// var query = _queryBuilder
        ///     .SetFilter(c => c.IsActive)
        ///     .Build();
        /// 
        /// var cars = await _carRepository.GetAllAsync(query);
        /// 
        /// // Builder is now reset and ready for next query
        /// var anotherQuery = _queryBuilder
        ///     .SetFilter(c => c.Brand == "Toyota")
        ///     .Build();
        /// </code>
        /// </example>
        public QueryConfig<TEntity> Build()
        {
            var query = _query;
            Reset();
            return query;
        }

        /// <summary>
        /// Resets the builder to its initial state.
        /// Creates a new empty QueryConfig object.
        /// </summary>
        /// <remarks>
        /// This method is automatically called after Build().
        /// Can also be called manually before starting a new query configuration.
        /// Ensures that previous configurations don't affect new queries.
        /// </remarks>
        /// <example>
        /// <code>
        /// // Manual reset before building a new query
        /// _queryBuilder.Reset();
        /// 
        /// var query = _queryBuilder
        ///     .SetFilter(p => p.IsActive)
        ///     .SetTake(10)
        ///     .Build();
        /// 
        /// // No need to manually reset here, Build() does it automatically
        /// var nextQuery = _queryBuilder
        ///     .SetFilter(p => p.Price > 100)
        ///     .Build();
        /// </code>
        /// </example>
        public void Reset()
        {
            _query = new QueryConfig<TEntity> { };
        }

        /// <summary>
        /// Sets whether Entity Framework change tracking should be disabled.
        /// </summary>
        /// <param name="asNoTracking">
        /// True: Disables change tracking (improves performance for read-only operations).
        /// False: Enables change tracking (required for Update/Delete operations).
        /// </param>
        /// <returns>
        /// The builder instance itself, enabling method chaining.
        /// </returns>
        /// <remarks>
        /// Default value in QueryConfig is true (AsNoTracking enabled).
        /// Use false when you need to track changes for Update or Delete operations.
        /// AsNoTracking improves query performance by skipping change tracking overhead.
        /// </remarks>
        /// <example>
        /// <code>
        /// // Read-only query (default behavior, best performance)
        /// var query = _queryBuilder
        ///     .SetFilter(c => c.CarId == id)
        ///     .SetAsNoTracking(true)
        ///     .Build();
        /// var car = await _carRepository.GetAsync(query);
        /// 
        /// // Query for update (enable tracking)
        /// var updateQuery = _queryBuilder
        ///     .SetFilter(c => c.CarId == id)
        ///     .SetAsNoTracking(false)
        ///     .Build();
        /// var carToUpdate = await _carRepository.GetAsync(updateQuery);
        /// carToUpdate.Brand = "Updated Brand";
        /// await _carRepository.UpdateAsync(carToUpdate);
        /// </code>
        /// </example>
        public IDbQueryBuilder<TEntity> SetAsNoTracking(bool asNoTracking)
        {
            _query.AsNoTracking = asNoTracking;
            return this;
        }

        /// <summary>
        /// Sets the filter expression for WHERE conditions.
        /// </summary>
        /// <param name="filter">Lambda expression that determines the WHERE condition</param>
        /// <returns>
        /// The builder instance itself, enabling method chaining.
        /// </returns>
        /// <remarks>
        /// Multiple SetFilter calls will overwrite the previous filter.
        /// To combine multiple conditions, use &amp;&amp; (AND) or || (OR) operators in a single expression.
        /// The filter expression is converted to SQL WHERE clause by Entity Framework.
        /// </remarks>
        /// <example>
        /// <code>
        /// // Simple filter
        /// var query = _queryBuilder
        ///     .SetFilter(c => c.Brand == "Toyota")
        ///     .Build();
        /// 
        /// // Multiple conditions with AND
        /// var query = _queryBuilder
        ///     .SetFilter(c => c.Brand == "Toyota" &amp;&amp; c.Model == "Corolla" &amp;&amp; c.Year > 2020)
        ///     .Build();
        /// 
        /// // Using variables in filter
        /// var brand = "Honda";
        /// var minYear = 2018;
        /// var query = _queryBuilder
        ///     .SetFilter(c => c.Brand == brand &amp;&amp; c.Year >= minYear)
        ///     .Build();
        /// 
        /// // Complex filter with OR
        /// var query = _queryBuilder
        ///     .SetFilter(c => 
        ///         (c.Brand == "Toyota" || c.Brand == "Honda") &amp;&amp; 
        ///         c.Price < 50000)
        ///     .Build();
        /// 
        /// // Filter with navigation properties
        /// var query = _queryBuilder
        ///     .SetFilter(c => c.OwnerKeyNavigation.Name.Contains("John"))
        ///     .Build();
        /// </code>
        /// </example>
        public IDbQueryBuilder<TEntity> SetFilter(Expression<Func<TEntity, bool>> filter)
        {
            _query.Filter = filter;
            return this;
        }

        /// <summary>
        /// Sets navigation properties to be loaded with eager loading (Include).
        /// </summary>
        /// <param name="includes">
        /// Variable number of navigation property selectors to be loaded.
        /// Each expression selects a navigation property to include.
        /// </param>
        /// <returns>
        /// The builder instance itself, enabling method chaining.
        /// </returns>
        /// <remarks>
        /// Used to prevent N+1 query problem by loading related data in a single query.
        /// Multiple navigation properties can be loaded at once.
        /// Nested navigation properties can be specified using dot notation.
        /// The includes parameter is converted to a list internally.
        /// </remarks>
        /// <example>
        /// <code>
        /// // Single include
        /// var query = _queryBuilder
        ///     .SetIncludes(c => c.OwnerKeyNavigation)
        ///     .Build();
        /// 
        /// // Multiple includes
        /// var query = _queryBuilder
        ///     .SetIncludes(
        ///         c => c.OwnerKeyNavigation,
        ///         c => c.Brand,
        ///         c => c.Model
        ///     )
        ///     .Build();
        /// 
        /// // Nested include (loading Owner and their Devices)
        /// var query = _queryBuilder
        ///     .SetIncludes(c => c.OwnerKeyNavigation.Devices)
        ///     .Build();
        /// 
        /// // Real-world example: Getting cars with owner and all owner's devices
        /// var query = _queryBuilder
        ///     .SetFilter(c => c.Brand == "Toyota")
        ///     .SetIncludes(
        ///         c => c.OwnerKeyNavigation,           // Include owner
        ///         c => c.OwnerKeyNavigation.Devices    // Include owner's devices
        ///     )
        ///     .Build();
        /// var cars = await _carRepository.GetAllAsync(query);
        /// </code>
        /// </example>
        public IDbQueryBuilder<TEntity> SetIncludes(params Expression<Func<TEntity, object>>[] includes)
        {
            _query.Includes = includes.ToList();
            return this;
        }

        /// <summary>
        /// Sets sorting operations (OrderBy/ThenBy).
        /// </summary>
        /// <param name="orderBys">
        /// Variable number of tuples containing property selectors and sort directions.
        /// Each tuple format: (KeySelector: property expression, Descending: true/false)
        /// </param>
        /// <returns>
        /// The builder instance itself, enabling method chaining.
        /// </returns>
        /// <remarks>
        /// The first tuple is used as OrderBy or OrderByDescending.
        /// Subsequent tuples are used as ThenBy or ThenByDescending.
        /// The order of tuples determines the sorting priority.
        /// The orderBys parameter is converted to a list internally.
        /// </remarks>
        /// <example>
        /// <code>
        /// // Single sort - ascending
        /// var query = _queryBuilder
        ///     .SetOrderBy((c => c.Brand, false))
        ///     .Build();
        /// 
        /// // Single sort - descending
        /// var query = _queryBuilder
        ///     .SetOrderBy((c => c.CreatedDate, true))
        ///     .Build();
        /// 
        /// // Multiple sorts (named tuple syntax for clarity)
        /// var query = _queryBuilder
        ///     .SetOrderBy(
        ///         (KeySelector: c => c.Brand, Descending: false),    // First by brand A-Z
        ///         (KeySelector: c => c.Model, Descending: false),    // Then by model A-Z
        ///         (KeySelector: c => c.Year, Descending: true)       // Then by year newest first
        ///     )
        ///     .Build();
        /// 
        /// // Shorthand syntax
        /// var query = _queryBuilder
        ///     .SetOrderBy(
        ///         (c => c.Price, true),        // Descending by price
        ///         (c => c.CreatedDate, true)   // Then descending by date
        ///     )
        ///     .Build();
        /// 
        /// // Real-world pagination example: Get top 10 newest cars
        /// var query = _queryBuilder
        ///     .SetFilter(c => c.Brand == "Toyota")
        ///     .SetOrderBy((c => c.Year, true))
        ///     .SetTake(10)
        ///     .Build();
        /// </code>
        /// </example>
        public IDbQueryBuilder<TEntity> SetOrderBy(params (Expression<Func<TEntity, object>> KeySelector, bool Descending)[] orderBys)
        {
            _query.OrderBy = orderBys.ToList();
            return this;
        }

        /// <summary>
        /// Sets the number of records to skip for pagination.
        /// </summary>
        /// <param name="skip">Number of records to skip from the beginning of the result set</param>
        /// <returns>
        /// The builder instance itself, enabling method chaining.
        /// </returns>
        /// <remarks>
        /// Used together with SetTake for implementing pagination.
        /// Formula for pagination: Skip = (pageNumber - 1) * pageSize
        /// Should be used with SetOrderBy for consistent pagination results.
        /// </remarks>
        /// <example>
        /// <code>
        /// // Skip first 10 records
        /// var query = _queryBuilder
        ///     .SetSkip(10)
        ///     .SetTake(10)
        ///     .Build();
        /// 
        /// // Page 1 (records 1-10)
        /// var query = _queryBuilder
        ///     .SetSkip(0)
        ///     .SetTake(10)
        ///     .Build();
        /// 
        /// // Page 2 (records 11-20)
        /// var query = _queryBuilder
        ///     .SetSkip(10)
        ///     .SetTake(10)
        ///     .Build();
        /// 
        /// // Generic pagination method
        /// public async Task&lt;List&lt;Car&gt;&gt; GetCarsByPage(int pageNumber, int pageSize)
        /// {
        ///     var query = _queryBuilder
        ///         .SetOrderBy((c => c.CarId, false))  // Always order for consistent pagination
        ///         .SetSkip((pageNumber - 1) * pageSize)
        ///         .SetTake(pageSize)
        ///         .Build();
        ///     
        ///     return await _carRepository.GetAllAsync(query);
        /// }
        /// 
        /// // Usage
        /// var page1 = await GetCarsByPage(1, 20);  // First 20 cars
        /// var page2 = await GetCarsByPage(2, 20);  // Next 20 cars
        /// </code>
        /// </example>
        public IDbQueryBuilder<TEntity> SetSkip(int skip)
        {
            _query.Skip = skip;
            return this;
        }

        /// <summary>
        /// Sets the maximum number of records to retrieve.
        /// </summary>
        /// <param name="take">Maximum number of records to return</param>
        /// <returns>
        /// The builder instance itself, enabling method chaining.
        /// </returns>
        /// <remarks>
        /// Used to limit the result set size.
        /// Commonly used together with SetSkip for pagination.
        /// Can be used alone to get top N records.
        /// </remarks>
        /// <example>
        /// <code>
        /// // Get first 10 records
        /// var query = _queryBuilder
        ///     .SetTake(10)
        ///     .Build();
        /// 
        /// // Get top 5 most expensive cars
        /// var query = _queryBuilder
        ///     .SetOrderBy((c => c.Price, true))
        ///     .SetTake(5)
        ///     .Build();
        /// 
        /// // Pagination: Page 3 with 20 records per page
        /// var query = _queryBuilder
        ///     .SetOrderBy((c => c.CreatedDate, true))
        ///     .SetSkip(40)   // (3 - 1) * 20
        ///     .SetTake(20)
        ///     .Build();
        /// 
        /// // Real-world example: Get latest 10 active cars with owner details
        /// var query = _queryBuilder
        ///     .SetFilter(c => c.IsActive)
        ///     .SetIncludes(c => c.OwnerKeyNavigation)
        ///     .SetOrderBy((c => c.CreatedDate, true))
        ///     .SetTake(10)
        ///     .Build();
        /// var latestCars = await _carRepository.GetAllAsync(query);
        /// </code>
        /// </example>
        public IDbQueryBuilder<TEntity> SetTake(int take)
        {
            _query.Take = take;
            return this;
        }
    }
}
