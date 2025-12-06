using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;

namespace EFCORE_INTERCEPTOR.Interceptors
{
    public class MyCommandInterceptor : DbCommandInterceptor
    {
        public override InterceptionResult<int> NonQueryExecuting(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<int> result)
        {
            Console.WriteLine("[EF SQL] " + command.CommandText);
            return base.NonQueryExecuting(command, eventData, result);
        }
    }
}
