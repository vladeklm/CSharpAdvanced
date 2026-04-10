using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Store.CommandParser
{
    public static class CommandNamesxtention
    {
        public static ReadOnlySpan<char> AsCharSpan(this CommandNames name) => name switch
        {
            CommandNames.GET =>  "GET",
            CommandNames.SET =>  "SET",
            CommandNames.DELETE => "DELETE",
            _ => ""
        };
    }
}
