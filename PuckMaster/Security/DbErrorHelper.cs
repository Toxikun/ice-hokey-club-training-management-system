using System;
using System.Data.SqlClient;

namespace PuckMaster.Security
{
    /// <summary>
    /// Formats EF6 DbUpdateException and SqlException instances into user-friendly English messages.
    /// </summary>
    public static class DbErrorHelper
    {
        public static string FormatException(Exception ex)
        {
            if (ex == null) return "An unknown error occurred.";

            var sqlEx = FindSqlException(ex);
            if (sqlEx != null)
            {
                switch (sqlEx.Number)
                {
                    case 2627:
                    case 2601:
                        return "Duplicate entry detected: A record with the same unique identifier " +
                               "(National ID, Licence Number, Team Name, Serial Number, or Schedule slot) already exists.\n\n" +
                               $"Details: {sqlEx.Message}";
                    case 547:
                        return "Constraint violation: The operation violates a foreign key dependency or domain CHECK rule.\n\n" +
                               $"Details: {sqlEx.Message}";
                    case 50000:
                        return sqlEx.Message;
                    default:
                        return sqlEx.Message;
                }
            }

            var inner = ex;
            while (inner.InnerException != null)
                inner = inner.InnerException;
            return inner.Message;
        }

        private static SqlException FindSqlException(Exception ex)
        {
            var current = ex;
            while (current != null)
            {
                if (current is SqlException sqlEx)
                    return sqlEx;
                current = current.InnerException;
            }
            return null;
        }
    }
}
