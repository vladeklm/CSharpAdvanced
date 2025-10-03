using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store
{
    public ref struct CommandParserResult
    {
        public ReadOnlySpan<char> Command { get; set; } = ReadOnlySpan<char>.Empty;
        public ReadOnlySpan<char> Key { get; set; } = ReadOnlySpan<char>.Empty;
        public ReadOnlySpan<char> Value { get; set; } = ReadOnlySpan<char>.Empty;

        public CommandParserResult(ReadOnlySpan<char> command, ReadOnlySpan<char> key, ReadOnlySpan<char> value)
        {
            Command = command;
            Key = key;
            Value = value;
        }

    }
}
