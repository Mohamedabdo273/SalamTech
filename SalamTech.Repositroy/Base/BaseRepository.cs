using SalamTech.Core.Infrastructure;
using SalamTech.Core.Paging;
using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Threading.Tasks;

namespace SalamTech.Repositroy.Base
{
    ///-------------------------------------------------------------------------------------------------
    /// <summary>   A base repository. </summary>
    ///
    /// <typeparam name="T">    Generic type parameter. </typeparam>
    ///-------------------------------------------------------------------------------------------------
    
    public class BaseRepository<T> : IRepository<T> where T : class
    {
        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Constructor. </summary>
        ///
        /// <param name="dbFactory">    The database factory. </param>
        ///-------------------------------------------------------------------------------------------------
        IQueryable<T> query;
        public BaseRepository(IDbFactory dbFactory)
        {
            DbFactory = dbFactory;
            DbSet = DbContext.Set<T>();
        }

        /// <summary>   Context for the database. </summary>
        private ApplicationDbContext _dbContext;

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets a context for the database. </summary>
        ///
        /// <value> The database context. </value>
        ///-------------------------------------------------------------------------------------------------

        protected ApplicationDbContext DbContext
        {
            get { return _dbContext ?? (_dbContext = DbFactory.Initialize()); }
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Enables the dynamic filter. </summary>
        ///
        /// <param name="filterName">   Name of the dynamic filter. </param>
        ///-------------------------------------------------------------------------------------------------

        public void EnableFilter(string filterName)
        {
            // _dbContext.EnableDynamicFilter(filterName);
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Disables the dynamic filter. </summary>
        ///
        /// <param name="filterName">   Name of the dynamic filter. </param>
        ///-------------------------------------------------------------------------------------------------

        public void DisableFilter(string filterName)
        {
            //   _dbContext.DisableDynamicFilter(filterName);
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets or sets the set the database belongs to. </summary>
        ///
        /// <value> The database set. </value>
        ///-------------------------------------------------------------------------------------------------

        public DbSet<T> DbSet { get; set; }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets or sets the database factory. </summary>
        ///
        ///
        /// <value> The database factory. </value>
        ///-------------------------------------------------------------------------------------------------

        protected IDbFactory DbFactory
        {
            get;
            private set;
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Adds entity. </summary>
        ///
        /// <param name="entity">   The entity to delete. </param>
        ///
        /// <returns>   A T. </returns>
        ///-------------------------------------------------------------------------------------------------

        public virtual T Add(T entity)
        {
            DbSet.Add(entity);
            return entity;
        }

        public virtual async Task<EntityEntry<T>> AddAsync(T entity)
        {
            var dbset = await DbSet.AddAsync(entity);
            return dbset;
        }

        public virtual async Task AddRangAsync(IEnumerable<T> entity)
        {
           await DbSet.AddRangeAsync(entity);
          
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Updates the given entity. </summary>
        ///
        /// <param name="entity">   The entity to delete. </param>
        ///
        /// <returns>   A T. </returns>
        ///-------------------------------------------------------------------------------------------------

        public virtual T Update(T entity)
        {
            DbSet.Attach(entity);
            //_dbContext.Set<T>().AddOrUpdate(entity);            
            _dbContext.Entry(entity).State = EntityState.Modified;
            return entity;
        }
        public T Update(T item, params string[] changedPropertyNames)
        {
            _dbContext.Set<T>().Attach(item);
            foreach (var propertyName in changedPropertyNames)
            {
                // If we can't find the property, this line will throw an exception, 
                //which is good as we want to know about it
                _dbContext.Entry(item).Property(propertyName).IsModified = true;
            }
            return item;
        }
        public T Update(T entity, Expression<Func<T, object>>[] properties)
        {
            EntityEntry<T> entry = _dbContext.Entry(entity);
            entry.State = EntityState.Unchanged;
            foreach (var property in properties)
            {
                string propertyName = null;
                Expression bodyExpression = property.Body;
                if (bodyExpression is UnaryExpression unaryExpression && unaryExpression.NodeType == ExpressionType.Convert)
                {
                    bodyExpression = unaryExpression.Operand;
                }

                if (bodyExpression is MemberExpression memberExpression)
                {
                    propertyName = memberExpression.Member.Name;
                }

                if (string.IsNullOrWhiteSpace(propertyName))
                {
                    throw new ArgumentException("propertyName cannot be empty", nameof(properties));
                }

                entry.Property(propertyName).IsModified = true;
            }

            _dbContext.ChangeTracker.AutoDetectChangesEnabled = false;
            _dbContext.SaveChanges();
            return entity;
        }
        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Deletes the given where. </summary>
        ///
        /// <param name="entity">   The entity to delete. </param>
        ///-------------------------------------------------------------------------------------------------

        public virtual void Delete(T entity)
        {
            DbSet.Remove(entity);
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Updates the cross table. </summary>
        ///
        /// <param name="selectedObj">      The many-to-many relation object. </param>
        /// <param name="ExistingRecords">  Where condition that will be used to get existing records
        ///                                                                    for cross table. </param>
        /// <param name="entityName">       Name of the entity as it exists in dbContext. </param>
        ///-------------------------------------------------------------------------------------------------

        public virtual void UpdateCrossTable(List<T> selectedObj, Expression<Func<T, bool>> ExistingRecords, string entityName)
        {
            List<int> selectedIds = selectedObj != null ? selectedObj.Select(s => Convert.ToInt32(s.GetType().GetProperty("Id").GetValue(s))).ToList() : new List<int>();

            List<T> existingDBRecords = ((IQueryable)_dbContext.GetType().GetProperty(entityName).GetValue(_dbContext)).OfType<T>().Where(ExistingRecords).ToList();

            List<T> newEntitiesList = selectedObj != null ? selectedObj.Where(s => Convert.ToInt32(s.GetType().GetProperty("Id").GetValue(s)) == 0).Select(s => s).ToList() : new List<T>();
            //Update the current entity
            for (int i = 0; i < selectedIds.Count; i++)
            {
                if (selectedIds[i] == 0)
                {
                    continue;
                }

                var entity = DbSet.Find(selectedIds[i]);// get the current entity in database
                var newObj = selectedObj.FirstOrDefault(s => Convert.ToInt32(s.GetType().GetProperty("Id").GetValue(s)) == selectedIds[i]);

                if (entity != null && selectedIds[i] != 0)
                {
                    var createdByProp = entity.GetType().GetProperty("CreatedBy");
                    if (createdByProp != null)
                    {
                        var userCreatedId = createdByProp.GetValue(entity);
                        newObj.GetType().GetProperty("CreatedBy").SetValue(newObj, userCreatedId);
                    }

                    var createdateProp = entity.GetType().GetProperty("CreateDate");
                    if (createdateProp != null)
                    {
                        var userCreatedate = createdateProp.GetValue(entity);
                        newObj.GetType().GetProperty("CreateDate").SetValue(newObj, userCreatedate);
                    }
                    _dbContext.Entry(entity).CurrentValues.SetValues(newObj);
                }
            }

            // Delete the not existing entity in selected list from database
            var deleted = existingDBRecords.Where(x => !selectedIds.Contains(Convert.ToInt32(x.GetType().GetProperty("Id").GetValue(x)))).ToList();
            foreach (T obj in deleted)
            {
                DbSet.Remove(obj);
            }

            // Add new entity in databsae
            for (int i = 0; i < newEntitiesList.Count; i++)
            {
                DbSet.Add(newEntitiesList[i]);
            }
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Deletes the given where. </summary>
        ///
        /// <param name="where">    The where to get. </param>
        ///-------------------------------------------------------------------------------------------------

        public virtual void Delete(Expression<Func<T, bool>> where)
        {
            IEnumerable<T> objects = DbSet.Where<T>(where).AsEnumerable();
            foreach (T obj in objects)
            {
                DbSet.Remove(obj);
            }
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets by identifier. </summary>
        ///
        /// <param name="id">   The identifier. </param>
        ///
        /// <returns>   The by identifier. </returns>
        ///-------------------------------------------------------------------------------------------------

        public virtual T GetById(int id)
        {
            return DbSet.Find(id);
        }
        public virtual async Task<T> GetByIdAsync(int id, bool disableFilter = false)
        {
            //if (disableFilter)
            //{
            //    return await DbContext.Cities.IgnoreQueryFilters().FirstOrDefaultAsync(sa => sa.Id == id);




            //}
            //else
            //{
                return await DbSet.FindAsync(id);
            //}

        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets by identifier. </summary>
        ///
        /// <param name="id">   The identifier. </param>
        ///
        /// <returns>   The by identifier. </returns>
        ///-------------------------------------------------------------------------------------------------

        public virtual T GetById(long id)
        {
            return DbSet.Find(id);
        }

        public virtual async Task<T> GetByIdAsync(long id, bool disableFilter = false)
        {
            return await DbSet.FindAsync(id);
        }
        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets all. </summary>
        ///
        /// <returns>   all. </returns>
        ///-------------------------------------------------------------------------------------------------

        public virtual IQueryable<T> GetAll()
        {
            return DbSet;
        }
        public IQueryable<T> GetAllAsNoTracking()
        {
            return DbSet.AsNoTracking();
        }
        public virtual IQueryable<T> Where(Expression<Func<T, bool>> where)
        {
            return DbSet.Where(where);
        }
        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets all lists in this collection. </summary>
        ///
        /// <returns>
        ///     An enumerator that allows foreach to be used to process all lists in this collection.
        /// </returns>
        ///-------------------------------------------------------------------------------------------------

        public virtual IEnumerable<T> GetAllList()
        {
            return GetAll().AsEnumerable();
        }
        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets all lists in this collection. </summary>
        ///
        /// <returns>
        ///     An enumerator that allows foreach to be used to process all lists in this collection.
        /// </returns>
        ///-------------------------------------------------------------------------------------------------

        public virtual  Task<IAsyncEnumerable<T>> GetAllListAsync()
        {
            return Task.FromResult(DbSet.AsAsyncEnumerable());
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets the manies in this collection. </summary>
        ///
        /// <param name="where">    The where to get. </param>
        ///
        /// <returns>
        ///     An enumerator that allows foreach to be used to process the manies in this collection.
        /// </returns>
        ///-------------------------------------------------------------------------------------------------

        public virtual IEnumerable<T> GetMany(Expression<Func<T, bool>> where)
        {
            return DbSet.Where(where).AsEnumerable();
        }

        public virtual Task<IAsyncEnumerable<T>> GetManyAsync(Expression<Func<T, bool>> where)
        {
            return Task.FromResult(DbSet.Where(where).AsAsyncEnumerable());
        }
        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets a t using the given where. </summary>
        ///
        /// <param name="where">    The where to get. </param>
        ///
        /// <returns>   A T. </returns>
        ///-------------------------------------------------------------------------------------------------

        public T Get(Expression<Func<T, bool>> where)
        {
            return DbSet.Where(where).FirstOrDefault<T>();
        }

        public async Task<T> GetAsync(Expression<Func<T, bool>> where)
        {
            return await DbSet.Where(where).FirstOrDefaultAsync<T>();
        }
        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Enumerates all include in this collection. </summary>
        ///
        /// <param name="includeProperties">    A variable-length parameters list containing include
        ///                                     properties. </param>
        ///
        /// <returns>
        ///     An enumerator that allows foreach to be used to process all include in this collection.
        /// </returns>
        ///-------------------------------------------------------------------------------------------------

        public IEnumerable<T> AllInclude(params Expression<Func<T, object>>[] includeProperties)
        {
            return GetAllIncluding(includeProperties).AsEnumerable();
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Finds the includes in this collection. </summary>
        ///
        /// <param name="predicte"> The predicte. </param>
        ///
        /// <param name="predicate">            The predicate. </param>
        /// <param name="includeProperties">    A variable-length parameters list containing include
        ///                                                                      properties. </param>
        ///
        /// <returns>
        ///     An enumerator that allows foreach to be used to process the includes in this collection.
        /// </returns>
        ///-------------------------------------------------------------------------------------------------

        public IEnumerable<T> FindByInclude(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includeProperties)
        {
            var query = GetAllIncluding(includeProperties);
            return query.Where(predicate).AsEnumerable();
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Paged result. </summary>
        ///
        /// <typeparam name="TKey"> Type of the key. </typeparam>
        /// <param name="take">                 The take. </param>
        /// <param name="skip">                 The skip. </param>
        /// <param name="keySelector">          The key selector. </param>
        /// <param name="sortDirection">        (Optional) The sort direction. </param>
        /// <param name="includeProperties">    A variable-length parameters list containing include
        ///                                     properties. </param>
        ///
        /// <returns>   A ListPaged&lt;T&gt; </returns> 
        ///-------------------------------------------------------------------------------------------------

        public ListPaged<T> PagedResult<TKey>(int take, int skip, Expression<Func<T, TKey>> keySelector, string sortDirection = "ASC", bool disableFilter = false, params Expression<Func<T, object>>[] includeProperties)
        {
            if (disableFilter)
            {
                query = GetAllIncluding(includeProperties).IgnoreQueryFilters();
            }
            else
            {
                query = GetAllIncluding(includeProperties);
            }
            var count = query.Count();
            ListPaged<T> list = new ListPaged<T>
            {
                ResultCount = count,
                Result = sortDirection == "DESC" ? query.OrderByDescending(keySelector).Skip(skip).Take(take).ToList()
                                                 : query.OrderBy(keySelector).Skip(skip).Take(take).ToList()
            };
            return list;
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Paged result. </summary>
        ///
        /// <typeparam name="TKey"> Type of the key you want to sort by. </typeparam>
        /// <param name="take">                 The take. </param>
        /// <param name="skip">                 The skip. </param>
        /// <param name="keySelector">          The key selector. </param>
        /// <param name="predicate">            The predicate. </param>
        /// <param name="sortDirection">        (Optional) The sort direction. </param>
        /// <param name="includeProperties">    A variable-length parameters list containing include
        ///                                     properties. </param>
        ///
        /// <returns>   A ListPaged&lt;T&gt; </returns>
        ///-------------------------------------------------------------------------------------------------

        public ListPaged<T> PagedResult<TKey>(int take, int skip, Expression<Func<T, TKey>> keySelector, Expression<Func<T, bool>> predicate, string sortDirection = "ASC",  bool disableFilter = false,params Expression<Func<T, object>>[] includeProperties)
        {
            if (disableFilter)
            {
                query = GetAllIncluding(includeProperties).IgnoreQueryFilters();
            }
            else
            {
                query = GetAllIncluding(includeProperties);
            }
            var count = query.Where(predicate).Count();
            ListPaged<T> list = new ListPaged<T>
            {
                ResultCount = count,
                Result = sortDirection == "DESC" ? query.Where(predicate).OrderByDescending(keySelector).Skip(skip).Take(take).ToList()
                                                 : query.Where(predicate).OrderBy(keySelector).Skip(skip).Take(take).ToList()
            };
            return list;
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets all including. </summary>
        ///
        /// <param name="includeProperties">    A variable-length parameters list containing include
        ///                                     properties. </param>
        ///
        /// <returns>   all including. </returns>
        ///-------------------------------------------------------------------------------------------------

        public IQueryable<T> GetAllIncluding(params Expression<Func<T, object>>[] includeProperties)
        {
            IQueryable<T> queryable = DbSet.AsQueryable();
            return includeProperties.Aggregate(queryable, (current, includeProperty) => current.Include(includeProperty));
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Execute sql statement. </summary>
        ///
        /// <typeparam name="typ">  The type of return. </typeparam>
        /// <param name="queryStatment">    The Statement . </param>
        /// <param name="parameters">       The Parameter which is included in statement. </param>
        ///
        /// <returns>   return the "type" which you pass it. </returns>
        ///-------------------------------------------------------------------------------------------------

        public List<typ> ExecuteSQLQuery<typ>(string queryStatment, Hashtable parameters) where typ : class
        {
            var sqlParam = new List<object>();
            if (parameters != null && parameters.Count > 0)
            {
                foreach (DictionaryEntry entry in parameters)
                {
                    SqlParameter param = new SqlParameter()
                    {
                        ParameterName = entry.Key.ToString(),

                        Value = entry.Value == null ? DBNull.Value : entry.Value,
                    };

                    sqlParam.Add(param);
                }
            }

            return DbContext.Set<typ>().FromSqlRaw(queryStatment, sqlParam.ToArray()).ToList();
            //return DbContext.Database.SqlQuery<typ>(queryStatment, sqlParam.ToArray()).ToList();
        }

        public void ExecuteSQLQuery(string queryStatment, Hashtable parameters)
        {
            var sqlParam = new List<object>();
            if (parameters != null && parameters.Count > 0)
            {
                foreach (DictionaryEntry entry in parameters)
                {
                    SqlParameter param = new SqlParameter()
                    {
                        ParameterName = entry.Key.ToString(),
                        Value = entry.Value
                    };
                    sqlParam.Add(param);
                }
            }

            DbContext.Database.ExecuteSqlRaw(queryStatment, sqlParam.ToArray());
        }
        public void RefreshEntity(T entity)
        {

            _dbContext.Entry<T>(entity).Reload();
        }

        public void RefreshEntity(T entity, params Expression<Func<T, object>>[] navigationProperties)
        {
            RefreshEntity(entity);
            foreach (var navigationProp in navigationProperties)
            {
                _dbContext.Entry<T>(entity).Reference(navigationProp).Load();
            }

        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Execute stored procedure statement and can return multiResult. </summary>
        ///
        /// <param name="storeProcedureName">    The name of stored procedure . </param>
        /// <param name="parameters">       The collection of Parameter for stored procedure. </param>
        /// <param name="lstDtoType">       The list of type for each result which is returned from stored procedure. </param>
        /// <returns>   return the list of IEnumerable. </returns>
        ///-------------------------------------------------------------------------------------------------

        public List<IEnumerable> ExecuteStoredProcedure(string storeProcedureName, Hashtable parameters, List<Type> lstDtoType)
        {
            var results = DbContext.MultipleResults(storeProcedureName).Execute(lstDtoType, parameters);
            return results;
        }
    }
}
