using AutoMapper;
using Newtonsoft.Json;
using SalamTech.BLL.FilterBuilder;

using SalamTech.DTO;
using SalamTech.DTO.DBQueriesDto;
using SalamTech.Repositroy.Base;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
//using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class FilterValue
    {
        public string Value { get; set; }
        public Operation Operator { get; set; } //= Operation.Contains;
    }
    public abstract class BaseBLL
    {

        private readonly IMapper _mapper;
        public BaseBLL(IMapper mapper)
        {
            _mapper = mapper;
        }
        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Entity has references. </summary>
        ///
        /// <typeparam name="T">    Generic type parameter. </typeparam>
        /// <param name="id">               The identifier. </param>
        /// <param name="schemaName">       Name of the schema. </param>
        /// <param name="parentTableName">  Name of the parent table. </param>
        /// <param name="repository">       The entity repository. </param>
        /// <param name="excludedTables">   (Optional) The excluded tables comma seperated and must be
        ///                                 quoted with square brackets ex.:[SchemaName].[TableName],
        ///                                 [SchemaName].[TableName]. </param>
        ///
        /// <returns>   A CheckDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        protected virtual CheckDto EntityHasReferences<T>(long id, string schemaName, string parentTableName, IRepository<T> repository, string excludedTables = "") where T : class
        {
            Hashtable hashParam = new Hashtable
            {
                ["RefId"] = id,
                ["SchemaName"] = schemaName,
                ["ParentTableName"] = parentTableName,
                ["ExcludedTables"] = excludedTables
            };
            var result = repository.ExecuteSQLQuery<CheckDto>("EXEC CheckIfDependenciesExist @RefId, @SchemaName, @ParentTableName, @ExcludedTables", hashParam).FirstOrDefault();

            return result;
        }
       
        ///---------------------------------------------------------------      ----------------------------------
        /// <summary>   Gets paged list&lt;OutputDto&gt; </summary>
        ///
        /// <typeparam name="T1">   Output Dto. </typeparam>
        /// <typeparam name="T2">   Entity. </typeparam>
        /// <typeparam name="TKey"> Type of the key. </typeparam>
        /// <param name="pagedDto">         The paged dto of type FilteredResultRequestDto. </param>
        /// <param name="repository">       The entity repository. </param>
        /// <param name="orderExpression">  The column to order by in lambda expression. </param>
        /// <param name="searchExpression"> The columns to search by in lambda expression. </param>
        /// <param name="sortDirection">    (Optional) The sort direction. </param>
        ///
        /// <returns>   The paged list&lt;OutputDto&gt; </returns>
        ///-------------------------------------------------------------------------------------------------

        protected virtual PagedResultDto<T1> GetPagedList<T1, T2, TKey>(FilteredResultRequestDto pagedDto, IRepository<T2> repository, Expression<Func<T2, TKey>> orderExpression, Expression<Func<T2, bool>> searchExpression, string sortDirection = "ASC",bool disableFilter=false) where T1 : class where T2 : class
        {
            Dictionary<string, FilterValue> filters = null;
            if (pagedDto.Filter != null)
                filters = JsonConvert.DeserializeObject<Dictionary<string, FilterValue>>(pagedDto.Filter);

            var filterBuilder = new FilterBuilder.Generic.Filter<T2>();
            PagedResultDto<T1> result = new PagedResultDto<T1>();
            //01- Get All Case - Without Search terms & No Filters
            if (searchExpression == null && (filters == null || filters.Count == 0))
            {
                var entityList = repository.PagedResult(pagedDto.MaxResultCount, pagedDto.SkipCount, orderExpression, sortDirection,disableFilter); // x => x.Id.ToString()
                result.Items = _mapper.Map<List<T1>>(entityList.Result, opts => opts.Items["Lang"] = pagedDto.Lang);
                result.TotalCount = entityList.ResultCount;
            }
            //02- Get All filtered - With Search term & With providing Filters
            else if (searchExpression != null && filters?.Count > 0)
            {
                foreach (var item in filters)
                {
                    filterBuilder.By(item.Key, item.Value.Operator, item.Value.Value);
                }

                var entityList = repository.PagedResult(pagedDto.MaxResultCount, pagedDto.SkipCount, orderExpression, filterBuilder.BuildExpression().And(searchExpression), sortDirection,disableFilter);//x => x.Id.ToString()
                result.Items = _mapper.Map<List<T1>>(entityList.Result, opts => opts.Items["Lang"] = pagedDto.Lang);
                result.TotalCount = entityList.ResultCount;
            }
            //03- Get All filtered - Without Search term but With providing Filters
            else if (searchExpression == null && filters.Count > 0)
            {
                foreach (var item in filters)
                {
                    if (!string.IsNullOrWhiteSpace(item.Value.Value))
                        filterBuilder.By(item.Key, item.Value.Operator, item.Value.Value);
                }

                var entityList = repository.PagedResult(pagedDto.MaxResultCount, pagedDto.SkipCount, orderExpression, filterBuilder.BuildExpression(), sortDirection,disableFilter); //x => x.Id.ToString()
                result.Items = _mapper.Map<List<T1>>(entityList.Result, opts => opts.Items["Lang"] = pagedDto.Lang);
                result.TotalCount = entityList.ResultCount;
            }
            //04- Get Specific entity - With Search term but Without providing any Filters
            else
            {
                var entityList = repository.PagedResult(pagedDto.MaxResultCount, pagedDto.SkipCount, orderExpression, searchExpression, sortDirection,disableFilter); //x => x.Id.ToString(), queryExpression
                result.Items = _mapper.Map<List<T1>>(entityList.Result, opts => opts.Items["Lang"] = pagedDto.Lang);
                result.TotalCount = entityList.ResultCount;
            }
            return result;
        }

      

    }
}



