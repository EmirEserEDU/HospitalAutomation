using System.Linq.Expressions;

namespace Core.DataAccess.Query.Concrete
{
    /// <summary>
    /// Advanced configuration class for database queries.
    /// Manages filtering, sorting, pagination, and loading related data operations.
    /// </summary>
    /// <typeparam name="TEntity">The entity type to be queried</typeparam>
    /// <remarks>
    /// This class is used with the Repository pattern to create complex database queries
    /// in a type-safe and readable manner.
    /// </remarks>
    /// <example>
    /// <code>
    /// var config = new QueryConfig&lt;Product&gt
    /// {
    ///     Filter = p => p.IsActive &amp;&amp; p.Price > 100,
    ///     Includes = new List&lt;Expression&lt;Func&lt;Product, object&gt;&gt;&gt; { p => p.Category },
    ///     OrderBy = new List&lt;(Expression&lt;Func&lt;Product, object&gt;&gt;, bool)&gt;
    ///     {
    ///         (p => p.Price, descending: true)
    ///     },
    ///     Skip = 0,
    ///     Take = 10
    /// };
    /// </code>
    /// </example>
    public class QueryConfig<TEntity> where TEntity : class, new()
    {
        /// <summary>
        /// Filter expression that determines WHERE conditions.
        /// </summary>
        /// <remarks>
        /// This property contains the lambda expression to be passed to the LINQ Where method.
        /// If null, no filtering is applied.
        /// </remarks>
        /// <example>
        /// <code>
        /// Filter = p => p.IsActive &amp;&amp; p.CreatedDate > DateTime.Now.AddDays(-30)
        /// </code>
        /// </example>
        public Expression<Func<TEntity, bool>>? Filter { get; set; }

        /// <summary>
        /// List of include expressions used to load related (navigation) properties with eager loading.
        /// </summary>
        /// <remarks>
        /// Contains lambda expressions to be passed to Entity Framework's Include method.
        /// Used to prevent N+1 query problem.
        /// </remarks>
        /// <example>
        /// <code>
        /// Includes = new List&lt;Expression&lt;Func&lt;Product, object&gt;&gt;&gt;
        /// {
        ///     p => p.Category,
        ///     p => p.Supplier
        /// }
        /// </code>
        /// </example>
        public List<Expression<Func<TEntity, object>>>? Includes { get; set; }

        /// <summary>
        /// List of expressions to be used for sorting operations.
        /// Each tuple contains the property selector for sorting and the sort direction (ascending/descending).
        /// </summary>
        /// <remarks>
        /// OrderBy and ThenBy methods are applied according to the list order.
        /// The first element is used as OrderBy/OrderByDescending, subsequent elements are used as ThenBy/ThenByDescending.
        /// </remarks>
        /// <example>
        /// <code>
        /// OrderBy = new List&lt;(Expression&lt;Func&lt;Product, object&gt;&gt;, bool)&gt;
        /// {
        ///     (p => p.Category.Name, descending: false),  // First by category ascending
        ///     (p => p.Price, descending: true)            // Then by price descending
        /// }
        /// </code>
        /// </example>
        public List<(Expression<Func<TEntity, object>> KeySelector, bool Descending)>? OrderBy { get; set; }

        /// <summary>
        /// Number of records to skip for pagination.
        /// </summary>
        /// <remarks>
        /// Passed to LINQ Skip method. If null, skip operation is not applied.
        /// Used in pagination operations.
        /// </remarks>
        /// <example>
        /// <code>
        /// // To get the 2nd page (10 records per page)
        /// Skip = 10,
        /// Take = 10
        /// </code>
        /// </example>
        public int? Skip { get; set; }

        /// <summary>
        /// Maximum number of records to retrieve.
        /// </summary>
        /// <remarks>
        /// Passed to LINQ Take method. If null, take operation is not applied.
        /// Used in pagination operations.
        /// </remarks>
        /// <example>
        /// <code>
        /// Take = 10 // Get maximum 10 records
        /// </code>
        /// </example>
        public int? Take { get; set; }

        /// <summary>
        /// Specifies whether Entity Framework change tracking feature should be disabled.
        /// Default value: true
        /// </summary>
        /// <remarks>
        /// It is recommended to set this to true for read-only scenarios. This improves performance.
        /// Should be false if Update or Delete operations will be performed.
        /// Using AsNoTracking prevents Entity Framework from tracking entity changes in memory.
        /// </remarks>
        /// <example>
        /// <code>
        /// AsNoTracking = true  // For read-only operations
        /// AsNoTracking = false // If updating
        /// </code>
        /// </example>
        public bool AsNoTracking { get; set; } = true;
    }
}
