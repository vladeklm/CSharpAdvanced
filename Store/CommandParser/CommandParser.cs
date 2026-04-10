namespace Store.CommandParser
{
    public static class CommandParser
    {
        public static CommandParserResult<char> Parse(ReadOnlySpan<char> line, char delimiter = ' ')
        {
            ReadOnlySpan<char> command;
            ReadOnlySpan<char> key;
            ReadOnlySpan<char> value;

            var commandIndexes = ReadArgumentIndexes(line, 0, delimiter);

            if (commandIndexes.start == -1 || commandIndexes.end == line.Length)
            {
                return new CommandParserResult<char>();
            }

            command = line.Slice(commandIndexes.start, commandIndexes.end - commandIndexes.start);
            
            var keyIndexes = ReadArgumentIndexes(line.Slice(commandIndexes.end), commandIndexes.end, delimiter);

            if (keyIndexes.start == -1)
            {
                return new CommandParserResult<char>();
            }

            key = line.Slice(keyIndexes.start, keyIndexes.end - keyIndexes.start);

            if (keyIndexes.end == line.Length)
            {
                if (CommandNames.GET.AsCharSpan().SequenceEqual(command) 
                    || CommandNames.DELETE.AsCharSpan().SequenceEqual(command))
                {
                    return new CommandParserResult<char>(command, key, ReadOnlySpan<char>.Empty);
                }
                else
                {
                    return new CommandParserResult<char>();
                }
            }

            var valueIndexes = ReadArgumentIndexes(line.Slice(keyIndexes.end), keyIndexes.end, delimiter);
            if (valueIndexes.start == -1)
            {
                if (CommandNames.GET.AsCharSpan().SequenceEqual(command)
                    || CommandNames.DELETE.AsCharSpan().SequenceEqual(command))
                {
                    return new CommandParserResult<char>(command, key, ReadOnlySpan<char>.Empty);
                }
                else
                {
                    return new CommandParserResult<char>();
                }
            }

            value = line.Slice(valueIndexes.start, valueIndexes.end - valueIndexes.start);

            if (valueIndexes.end != line.Length &&
                ReadArgumentIndexes(line.Slice(valueIndexes.end), valueIndexes.end, delimiter).start != -1)
            {
                return new CommandParserResult<char>();
            }

            if (CommandNames.SET.AsCharSpan().SequenceEqual(command))
            {
                return new CommandParserResult<char>(command, key, value);
            }
            else
            {
                return new CommandParserResult<char>();
            }
        }

        private static (int start, int end) ReadArgumentIndexes(ReadOnlySpan<char> line, int diff, char delimiter)
        {
            var start = 0;

            while (start < line.Length && line[start] == delimiter)
                start++;

            if (start == line.Length)
                return (-1, -1);

            var end = line.Slice(start).IndexOf(delimiter);
            
            if (end == -1)
                return (start + diff, line.Length + diff);

            return (start + diff, start + end + diff);
        }
    }
}
