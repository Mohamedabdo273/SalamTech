using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Infrastructure
{
    /// <summary>   A unit of work. </summary>
    public class UnitOfWork : IUnitOfWork
    {
        /// <summary>   The database factory. </summary>
        private readonly IDbFactory _dbFactory;

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Constructor. </summary>
        ///
        /// <param name="dbFactory">    The database factory. </param>
        ///-------------------------------------------------------------------------------------------------

        public UnitOfWork(IDbFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Gets a context for the database. </summary>
        ///
        /// <value> The database context. </value>
        ///-------------------------------------------------------------------------------------------------

        public ApplicationDbContext DbContext
        {
            get
            {
                return _dbFactory.Initialize();
            }
        }

        /// <summary>   Commits this object. </summary>
        public void Commit()
        {
            DbContext.Commit();
        }
        /// <summary>   Disposed this object. </summary>
        public void Dispose()
        {
            DbContext.Dispose();
        }
    }
}
