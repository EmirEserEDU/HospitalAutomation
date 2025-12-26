using Core.DataAccess.Query.Concrete;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Core.DataAccess.EntityFramework
{
    /// <summary>
    /// Entity Framework Core-based generic repository base class.
    /// Implements the IEntityRepository interface and provides all basic CRUD operations.
    /// </summary>
    /// <typeparam name="TEntity">The entity type to be managed by the repository. Must have class and new() constraints.</typeparam>
    /// <typeparam name="TContext">The DbContext type to be used. Must inherit from DbContext and have new() constraint.</typeparam>
    /// <remarks>
    /// This class performs database operations using Entity Framework Core.
    /// Each method creates its own DbContext instance and disposes it at the end of the operation (using pattern).
    /// Concrete repository classes should inherit from this class.
    /// Virtual methods can be overridden when necessary.
    /// </remarks>
    /// <example>
    /// <code>
    /// public class ProductRepository : EntitiyRepositoryBase&lt;Product, MyDbContext&gt;, IProductRepository
    /// {
    ///     // Custom methods can be added here
    /// }
    /// </code>
    /// </example>
    public class EfEntityRepositoryBase<TEntity, TContext> : IEntityRepository<TEntity>
        where TEntity : class, new()
        where TContext : DbContext, new()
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
        /// Uses FirstOrDefaultAsync.
        /// Returns null in case of error.
        /// A new DbContext instance is created and disposed for each call.
        /// </remarks>
        public virtual async Task<TEntity?> GetAsync(
            Expression<Func<TEntity, bool>> filter,
            params Expression<Func<TEntity, object>>[] includes
            )
        {
            using (TContext context = new TContext())
            {
                try
                {
                    IQueryable<TEntity> query = context.Set<TEntity>();

                    // Apply include operations
                    if (includes != null)
                    {
                        foreach (var include in includes)
                        {
                            query = query.Include(include);
                        }
                    }

                    if (filter != null)
                    {
                        query = query.Where(filter);
                    }

                    return await query.FirstOrDefaultAsync();
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Retrieves a single entity using QueryConfig configuration.
        /// </summary>
        /// <param name="config">QueryConfig object containing the query configuration</param>
        /// <returns>
        /// The first entity matching the condition or null if not found.
        /// Returns Task&lt;TEntity?&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// Builds the query using the BuildQuery helper method.
        /// Supports sorting, filtering, include, and all other QueryConfig features.
        /// Returns null in case of error.
        /// </remarks>
        public virtual async Task<TEntity?> GetAsync(QueryConfig<TEntity> config)
        {
            using (TContext context = new TContext())
            {
                try
                {
                    var query = BuildQuery(context, config);
                    return await query.FirstOrDefaultAsync();
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }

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
        /// Uses ToListAsync.
        /// Returns an empty list in case of error.
        /// Should be used carefully for large datasets.
        /// </remarks>
        public virtual async Task<List<TEntity>> GetAllAsync(
            Expression<Func<TEntity, bool>> filter = null,
            params Expression<Func<TEntity, object>>[] includes
            )
        {
            using (TContext context = new TContext())
            {
                try
                {
                    IQueryable<TEntity> query = context.Set<TEntity>();

                    // Apply include operations
                    if (includes != null)
                    {
                        foreach (var include in includes)
                        {
                            query = query.Include(include);
                        }
                    }

                    if (filter != null)
                    {
                        query = query.Where(filter);
                    }

                    return await query.ToListAsync();
                }
                catch (Exception ex)
                {
                    return new List<TEntity>();
                }
            }

        }

        /// <summary>
        /// Retrieves all entities using QueryConfig configuration.
        /// </summary>
        /// <param name="config">QueryConfig object containing the query configuration</param>
        /// <returns>
        /// List of entities matching the condition. Returns an empty list if no records found.
        /// Returns Task&lt;List&lt;TEntity&gt;&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// Builds the query using the BuildQuery helper method.
        /// Ideal for using pagination, sorting, and filtering features together.
        /// Returns an empty list in case of error.
        /// </remarks>
        public virtual async Task<List<TEntity>> GetAllAsync(QueryConfig<TEntity> config)
        {
            using (TContext context = new TContext())
            {
                try
                {
                    var query = BuildQuery(context, config);
                    return await query.ToListAsync();
                }
                catch (Exception ex)
                {
                    return new List<TEntity>();
                }
            }
        }

        /// <summary>
        /// Returns the count of records matching the specified filter.
        /// </summary>
        /// <param name="filter">Lambda expression that determines the WHERE condition. If null, all records are counted.</param>
        /// <returns>
        /// Number of records matching the condition. Returns 0 in case of error.
        /// Returns Task&lt;int&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// Uses Entity Framework Core's CountAsync method.
        /// Executes a COUNT(*) query at the database level, which is performant.
        /// Returns 0 in case of error.
        /// </remarks>
        public virtual async Task<int> CountAsync(Expression<Func<TEntity, bool>>? filter = null)
        {
            using (TContext context = new TContext())
            {
                try
                {
                    IQueryable<TEntity> query = context.Set<TEntity>();
                    
                    if (filter != null)
                    {
                        query = query.Where(filter);
                    }

                    return await query.CountAsync();
                }
                catch (Exception ex)
                {
                    return 0;
                }
            }
        }

        /// <summary>
        /// Checks whether at least one record matching the specified predicate exists.
        /// </summary>
        /// <param name="predicate">Lambda expression that determines the condition to check</param>
        /// <returns>
        /// True if at least one record exists, false if not or in case of error.
        /// Returns Task&lt;bool&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// Uses Entity Framework Core's AnyAsync method.
        /// Executes an EXISTS query at the database level, which is performant.
        /// Returns false in case of error.
        /// </remarks>
        public virtual async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate)
        {
            using (TContext context = new TContext())
            {
                try
                {
                    return await context.Set<TEntity>().AnyAsync(predicate);
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// Checks whether all records match the specified predicate.
        /// </summary>
        /// <param name="predicate">Lambda expression that determines the condition to check</param>
        /// <returns>
        /// True if all records match the condition (or if no records exist), false otherwise.
        /// Returns Task&lt;bool&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// Uses Entity Framework Core's AllAsync method.
        /// Executes a query at the database level to check if any record does NOT match the condition.
        /// Returns true for empty result sets (mathematical convention).
        /// This is more readable than using !AnyAsync(x => !predicate(x)).
        /// Returns false in case of error.
        /// </remarks>
        public virtual async Task<bool> AllAsync(Expression<Func<TEntity, bool>> predicate)
        {
            using (TContext context = new TContext())
            {
                try
                {
                    return await context.Set<TEntity>().AllAsync(predicate);
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// Builds an IQueryable query using the QueryConfig object.
        /// Centrally manages all query configuration operations.
        /// </summary>
        /// <param name="context">DbContext instance to be used</param>
        /// <param name="config">QueryConfig object containing the query configuration</param>
        /// <returns>Configured IQueryable&lt;TEntity&gt; object</returns>
        /// <remarks>
        /// This method builds the query in the following order:
        /// 1. AsNoTracking (if true in config)
        /// 2. Includes (loads navigation properties)
        /// 3. Filter (WHERE conditions)
        /// 4. OrderBy/ThenBy (sorting)
        /// 5. Skip (skip records for pagination)
        /// 6. Take (maximum number of records for pagination)
        /// 
        /// Being protected, it can only be accessed from derived classes.
        /// Can be overridden for customization.
        /// </remarks>
        protected virtual IQueryable<TEntity> BuildQuery(TContext context, QueryConfig<TEntity> config)
        {
            IQueryable<TEntity> query = context.Set<TEntity>();

            // AsNoTracking
            if (config.AsNoTracking)
            {
                query = query.AsNoTracking();
            }

            // Includes
            if (config.Includes != null)
            {
                foreach (var include in config.Includes)
                {
                    query = query.Include(include);
                }
            }

            // Filter
            if (config.Filter != null)
            {
                query = query.Where(config.Filter);
            }

            // OrderBy
            if (config.OrderBy != null && config.OrderBy.Any())
            {
                IOrderedQueryable<TEntity>? orderedQuery = null;

                foreach (var (keySelector, descending) in config.OrderBy)
                {
                    if (orderedQuery == null)
                    {
                        orderedQuery = descending
                            ? query.OrderByDescending(keySelector)
                            : query.OrderBy(keySelector);
                    }
                    else
                    {
                        orderedQuery = descending
                            ? orderedQuery.ThenByDescending(keySelector)
                            : orderedQuery.ThenBy(keySelector);
                    }
                }

                query = orderedQuery!;
            }

            // Pagination
            if (config.Skip.HasValue)
            {
                query = query.Skip(config.Skip.Value);
            }

            if (config.Take.HasValue)
            {
                query = query.Take(config.Take.Value);
            }

            return query;
        }

        /// <summary>
        /// Adds a new entity to the database.
        /// </summary>
        /// <param name="entity">Entity object to be added</param>
        /// <returns>
        /// The added entity (with auto-generated fields like ID) if successful, null otherwise.
        /// Returns Task&lt;TEntity?&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// SaveChangesAsync is called automatically.
        /// Identity/Auto-increment fields are populated automatically and updated on the entity.
        /// Returns null in case of error.
        /// Should be used carefully as no transaction is used.
        /// </remarks>
        public virtual async Task<TEntity?> AddAsync(TEntity entity)
        {
            using (TContext context = new TContext())
            {
                try
                {
                    context.Set<TEntity>().Add(entity);
                    await context.SaveChangesAsync();
                    return entity;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Updates an existing entity.
        /// </summary>
        /// <param name="entity">Entity object to be updated. Primary key value must be populated.</param>
        /// <returns>
        /// True if update is successful, false otherwise.
        /// Returns Task&lt;bool&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// SaveChangesAsync is called automatically.
        /// All properties of the entity are updated (Full Update).
        /// Partial update requires special implementation.
        /// Returns false in case of error.
        /// </remarks>
        public virtual async Task<bool> UpdateAsync(TEntity entity)
        {
            using (TContext context = new TContext())
            {
                try
                {
                    context.Set<TEntity>().Update(entity);
                    return await context.SaveChangesAsync() > 0;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// Deletes the entity with the specified ID.
        /// </summary>
        /// <param name="id">Primary key value of the entity to be deleted</param>
        /// <returns>
        /// True if deletion is successful, false if record not found or error occurs.
        /// Returns Task&lt;bool&gt; as a result of the asynchronous operation.
        /// </returns>
        /// <remarks>
        /// First finds the record using FindAsync, then deletes it using Remove.
        /// SaveChangesAsync is called automatically.
        /// Returns false if record is not found.
        /// Exception may occur in case of foreign key constraint violation.
        /// Returns false in case of error.
        /// </remarks>
        public virtual async Task<bool> DeleteAsync(object id)
        {
            using (TContext context = new TContext())
            {
                try
                {
                    var entity = await context.Set<TEntity>().FindAsync(id);
                    if (entity == null) return false;
                    context.Set<TEntity>().Remove(entity);
                    return await context.SaveChangesAsync() > 0;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }
    }
}
