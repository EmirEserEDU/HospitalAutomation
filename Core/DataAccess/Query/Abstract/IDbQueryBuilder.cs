using Core.DataAccess.Query.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Core.DataAccess.Query.Abstract
{
    /// <summary>
    /// Builder pattern interface for creating QueryConfig objects in a fluent and type-safe manner.
    /// Enables creating complex database queries step by step.
    /// </summary>
    /// <typeparam name="TEntity">The entity type to be queried. Must have class and new() constraints.</typeparam>
    /// <remarks>
    /// This interface implements the Builder design pattern.
    /// Each method returns the builder itself, enabling method chaining (fluent API).
    /// After configuration is complete, the Build() method is called to get the final QueryConfig object.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Basic usage example
    /// var query = _queryBuilder
    ///     .SetFilter(p => p.IsActive)
    ///     .SetOrderBy((p => p.CreatedDate, true))
    ///     .SetSkip(0)
    ///     .SetTake(10)
    ///     .Build();
    /// 
    /// var products = await _productRepository.GetAllAsync(query);
    /// </code>
    /// </example>
    public interface IDbQueryBuilder<TEntity> where TEntity : class, new()
    {
        /// <summary>
        /// Resets the builder to its initial state.
        /// Creates a new empty QueryConfig object.
        /// </summary>
        /// <remarks>
        /// Should be called before starting a new query configuration.
        /// Clears all previous configurations and creates a clean slate.
        /// Automatically called after Build() method.
        /// </remarks>
        /// <example>
        /// <code>
        /// _queryBuilder.Reset();
        /// var query = _queryBuilder
        ///     .SetFilter(p => p.IsActive)
        ///     .Build();
        /// </code>
        /// </example>
        void Reset();

        /// <summary>
        /// Returns the configured QueryConfig object and resets the builder.
        /// </summary>
        /// <returns>
        /// The configured QueryConfig&lt;TEntity&gt; object.
        /// </returns>
        /// <remarks>
        /// This method should be called last in the method chain.
        /// After Build() is called, the builder is automatically reset.
        /// The returned QueryConfig object can be passed to repository methods.
        /// </remarks>
        /// <example>
        /// <code>
        /// var query = _queryBuilder
        ///     .SetFilter(c => c.Brand == "Toyota")
        ///     .SetIncludes(c => c.OwnerKeyNavigation)
        ///     .Build();
        /// 
        /// var cars = await _carRepository.GetAllAsync(query);
        /// </code>
        /// </example>
        QueryConfig<TEntity> Build();

        /// <summary>
        /// Sets the filter expression for WHERE conditions.
        /// </summary>
        /// <param name="filter">Lambda expression that determines the WHERE condition</param>
        /// <returns>
        /// The builder instance itself, enabling method chaining.
        /// </returns>
        /// <remarks>
        /// Multiple SetFilter calls will overwrite the previous filter.
        /// For complex conditions, combine them in a single expression using &amp;&amp; or ||.
        /// </remarks>
        /// <example>
        /// <code>
        /// // Single condition
        /// var query = _queryBuilder
        ///     .SetFilter(p => p.IsActive)
        ///     .Build();
        /// 
        /// // Multiple conditions combined
        /// var query = _queryBuilder
        ///     .SetFilter(p => p.IsActive &amp;&amp; p.Price > 100 &amp;&amp; p.Stock > 0)
        ///     .Build();
        /// 
        /// // Using variables in filter
        /// var minPrice = 50m;
        /// var query = _queryBuilder
        ///     .SetFilter(p => p.Price >= minPrice)
        ///     .Build();
        /// </code>
        /// </example>
        IDbQueryBuilder<TEntity> SetFilter(Expression<Func<TEntity, bool>> filter);

        /// <summary>
        /// Sets navigation properties to be loaded with eager loading (Include).
        /// </summary>
        /// <param name="includes">Navigation property selectors to be loaded</param>
        /// <returns>
        /// The builder instance itself, enabling method chaining.
        /// </returns>
        /// <remarks>
        /// Used to prevent N+1 query problem.
        /// Multiple navigation properties can be loaded at once.
        /// Nested navigation properties can be specified using dot notation (e.g., c => c.Owner.Address).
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
        /// // Nested include (deep include)
        /// var query = _queryBuilder
        ///     .SetIncludes(c => c.OwnerKeyNavigation.Devices)
        ///     .Build();
        /// </code>
        /// </example>
        IDbQueryBuilder<TEntity> SetIncludes(params Expression<Func<TEntity, object>>[] includes);

        /// <summary>
        /// Sets sorting operations (OrderBy/ThenBy).
        /// </summary>
        /// <param name="orderBys">
        /// Tuple array containing property selectors and sort directions.
        /// Each tuple: (Property Selector, Descending: true/false)
        /// </param>
        /// <returns>
        /// The builder instance itself, enabling method chaining.
        /// </returns>
        /// <remarks>
        /// The first tuple is used as OrderBy/OrderByDescending.
        /// Subsequent tuples are used as ThenBy/ThenByDescending.
        /// Multiple sorting criteria can be specified.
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
        /// // Multiple sorts
        /// var query = _queryBuilder
        ///     .SetOrderBy(
        ///         (c => c.Brand, false),      // First by brand ascending
        ///         (c => c.Model, false),      // Then by model ascending
        ///         (c => c.Price, true)        // Then by price descending
        ///     )
        ///     .Build();
        /// 
        /// // Named tuple syntax for clarity
        /// var query = _queryBuilder
        ///     .SetOrderBy(
        ///         (KeySelector: c => c.CarId, Descending: true)
        ///     )
        ///     .Build();
        /// </code>
        /// </example>
        IDbQueryBuilder<TEntity> SetOrderBy(params (Expression<Func<TEntity, object>> KeySelector, bool Descending)[] orderBys);

        /// <summary>
        /// Sets the number of records to skip for pagination.
        /// </summary>
        /// <param name="skip">Number of records to skip</param>
        /// <returns>
        /// The builder instance itself, enabling method chaining.
        /// </returns>
        /// <remarks>
        /// Used with Take for pagination operations.
        /// To get page N with pageSize records: Skip = (N - 1) * pageSize
        /// </remarks>
        /// <example>
        /// <code>
        /// // First page (10 records per page)
        /// var query = _queryBuilder
        ///     .SetSkip(0)
        ///     .SetTake(10)
        ///     .Build();
        /// 
        /// // Second page (10 records per page)
        /// var query = _queryBuilder
        ///     .SetSkip(10)
        ///     .SetTake(10)
        ///     .Build();
        /// 
        /// // Generic pagination helper
        /// int pageNumber = 3;
        /// int pageSize = 20;
        /// var query = _queryBuilder
        ///     .SetSkip((pageNumber - 1) * pageSize)
        ///     .SetTake(pageSize)
        ///     .Build();
        /// </code>
        /// </example>
        IDbQueryBuilder<TEntity> SetSkip(int skip);

        /// <summary>
        /// Sets the maximum number of records to retrieve.
        /// </summary>
        /// <param name="take">Maximum number of records</param>
        /// <returns>
        /// The builder instance itself, enabling method chaining.
        /// </returns>
        /// <remarks>
        /// Used to limit the number of results.
        /// Commonly used with Skip for pagination.
        /// </remarks>
        /// <example>
        /// <code>
        /// // Get top 10 records
        /// var query = _queryBuilder
        ///     .SetTake(10)
        ///     .Build();
        /// 
        /// // Get top 5 most expensive products
        /// var query = _queryBuilder
        ///     .SetOrderBy((p => p.Price, true))
        ///     .SetTake(5)
        ///     .Build();
        /// 
        /// // Pagination (page 2, 10 per page)
        /// var query = _queryBuilder
        ///     .SetSkip(10)
        ///     .SetTake(10)
        ///     .Build();
        /// </code>
        /// </example>
        IDbQueryBuilder<TEntity> SetTake(int take);

        /// <summary>
        /// Sets whether Entity Framework change tracking should be disabled.
        /// </summary>
        /// <param name="asNoTracking">
        /// True: Disables change tracking (default, recommended for read-only operations).
        /// False: Enables change tracking (required for Update/Delete operations).
        /// </param>
        /// <returns>
        /// The builder instance itself, enabling method chaining.
        /// </returns>
        /// <remarks>
        /// AsNoTracking improves performance for read-only queries.
        /// Should be set to false if you plan to update or delete the retrieved entities.
        /// Default value is true in QueryConfig.
        /// </remarks>
        /// <example>
        /// <code>
        /// // Read-only query (better performance)
        /// var query = _queryBuilder
        ///     .SetFilter(p => p.IsActive)
        ///     .SetAsNoTracking(true)
        ///     .Build();
        /// 
        /// // Query for updating entities
        /// var query = _queryBuilder
        ///     .SetFilter(p => p.Id == productId)
        ///     .SetAsNoTracking(false)  // Enable tracking for updates
        ///     .Build();
        /// 
        /// var product = await _productRepository.GetAsync(query);
        /// product.Price = 199.99m;
        /// await _productRepository.UpdateAsync(product);
        /// </code>
        /// </example>
        IDbQueryBuilder<TEntity> SetAsNoTracking(bool asNoTracking);
    }
}
