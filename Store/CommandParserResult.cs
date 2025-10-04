using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store
{
    public ref struct CommandParserResult<T>
    {
        public ReadOnlySpan<T> Command { get; set; } = ReadOnlySpan<T>.Empty;
        public ReadOnlySpan<T> Key { get; set; } = ReadOnlySpan<T>.Empty;
        public ReadOnlySpan<T> Value { get; set; } = ReadOnlySpan<T>.Empty;

        public CommandParserResult(ReadOnlySpan<T> command, ReadOnlySpan<T> key, ReadOnlySpan<T> value)
        {
            Command = command;
            Key = key;
            Value = value;
        }

    }
}
