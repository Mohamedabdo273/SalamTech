using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Infrastructure
{
    /// <summary>   Interface for unit of work. </summary>
    public interface IUnitOfWork
    {
        /// <summary>   Commits this object. </summary>
        void Commit();

        /// <summary>   Disposed this object. </summary>
        void Dispose();
    }
}
