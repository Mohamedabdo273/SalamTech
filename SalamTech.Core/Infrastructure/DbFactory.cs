using System;
using System.Collections.Generic;
using System.Text;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using SalamTech.Core.Entities;

namespace SalamTech.Core.Infrastructure
{

    /// <summary>   A database factory. </summary>
    public class DbFactory : IDbFactory
    {
        /// <summary>   Context for the database. </summary>
        private ApplicationDbContext _dbContext;
        /// <summary>   The connection. </summary>
        private readonly DbContextOptions<SalamTechDBContext> options;
        private readonly DbConnection _connection;

        /// <summary>   Default constructor. </summary>
        public DbFactory()
        {
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Constructor. </summary>
        ///
        /// <param name="_connection">  The connection. </param>
        ///-------------------------------------------------------------------------------------------------

        //public DbFactory(DbContextOptions<SalamTechContext> _options )
        //{
        //    options = _options;
        //}
        public DbFactory(DbConnection connection)
        {
            
            _connection = connection;
           if( _dbContext==null) 
                _dbContext = new ApplicationDbContext();
            _dbContext.Database.SetDbConnection(  _connection);
        }
        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Initializes this object./. </summary>
        ///
        /// <returns>   An ApplicationDbContext. </returns>
        ///-------------------------------------------------------------------------------------------------

        public ApplicationDbContext Initialize()
        {

            if (_connection == null)
            {
                return _dbContext ?? (_dbContext = new ApplicationDbContext());
            }
            else
            {
                var x = _dbContext ?? (_dbContext = new ApplicationDbContext());

                return x;
            }
        }
    }
}
