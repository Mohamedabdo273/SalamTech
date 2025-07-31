using System;
using System.Collections.Generic;
using System.Text;

namespace Helper.Secuirty
{
   public interface IPasswordHasher
    {
        //-------------------------------------------------------------------------------------------------
        /// <summary>   Hash password. </summary>
        ///
        /// <param name="password"> The password. </param>
        ///
        /// <returns>   A string. </returns>
        ///-------------------------------------------------------------------------------------------------

        string HashPassword(string password);

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Verify hashed password. </summary>
        ///
        /// <param name="hashedPassword">   The hashed password. </param>
        /// <param name="providedPassword"> The provided password. </param>
        ///
        /// <returns>   True if it succeeds, false if it fails. </returns>
        ///-------------------------------------------------------------------------------------------------

        bool VerifyHashedPassword(string providedPassword, string hashedPassword);
    }
}
