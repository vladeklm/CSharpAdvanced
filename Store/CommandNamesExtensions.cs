using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store
{
    internal static class CommandNamesExtensions
    {
        private static Dictionary<CommandNames, string> _mapping = new()
        {
            {CommandNames.GET, "GET" },
            {CommandNames.SET, "SET" },
            {CommandNames.DELETE, "DELETE" }
        };

        internal static string GetString(this CommandNames commandNames)
        {
            return _mapping[commandNames];
        }
    }
}
