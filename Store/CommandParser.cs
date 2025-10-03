using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Store
{
    public static class CommandParser
    {
        public static CommandParserResult Parse(ReadOnlySpan<char> line)
        {
            ReadOnlySpan<char> command;
            ReadOnlySpan<char> key;
            ReadOnlySpan<char> value;

            var commandIndexes = ReadArgumentIndexes(line, 0);

            if (commandIndexes.start == -1 || commandIndexes.end == line.Length)
            {
                return new CommandParserResult();
            }

            command = line.Slice(commandIndexes.start, commandIndexes.end - commandIndexes.start);
            
            var keyIndexes = ReadArgumentIndexes(line.Slice(commandIndexes.end), commandIndexes.end);

            if (keyIndexes.start == -1)
            {
                return new CommandParserResult();
            }

            key = line.Slice(keyIndexes.start, keyIndexes.end - keyIndexes.start);

            if (keyIndexes.end == line.Length)
            {
                if ("GET".AsSpan().SequenceEqual(command) ||"DELETE".AsSpan().SequenceEqual(command))
                {
                    return new CommandParserResult(command, key, ReadOnlySpan<char>.Empty);
                }
                else
                {
                    return new CommandParserResult();
                }
            }

            var valueIndexes = ReadArgumentIndexes(line.Slice(keyIndexes.end), keyIndexes.end);
            if (valueIndexes.start == -1)
            {
                if ("GET".AsSpan().SequenceEqual(command) || "DELETE".AsSpan().SequenceEqual(command))
                {
                    return new CommandParserResult(command, key, ReadOnlySpan<char>.Empty);
                }
                else
                {
                    return new CommandParserResult();
                }
            }

            value = line.Slice(valueIndexes.start, valueIndexes.end - valueIndexes.start);

            if (valueIndexes.end != line.Length &&
                ReadArgumentIndexes(line.Slice(valueIndexes.end), valueIndexes.end).start != -1)
            {
                return new CommandParserResult();
            }

            if ("SET".AsSpan().SequenceEqual(command))
            {
                return new CommandParserResult(command, key, value);
            }
            else
            {
                return new CommandParserResult();
            }
        }

        private static (int start, int end) ReadArgumentIndexes(ReadOnlySpan<char> line, int diff)
        {
            var start = 0;

            while (start < line.Length && line[start] == ' ')
                start++;

            if (start == line.Length)
                return (-1, -1);

            var end = line.Slice(start).IndexOf(' ');
            
            if (end == -1)
                return (start + diff, line.Length + diff);

            return (start + diff, start + end + diff);
        }
    }
}
