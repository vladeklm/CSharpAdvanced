using Store.CommandParser;

namespace StoreTests
{
    public class UnitTest
    {

        [Fact]
        public void TestValidSet()
        {
            var line = "SET user:1 data";
            var result = CommandParser.Parse(line);
            Assert.Equal("SET",result.Command);
            Assert.Equal("user:1", result.Key);
            Assert.Equal("data", result.Value);
        }

        [Fact]
        public void TestValidGet()
        {
            var line = "GET user:1";
            var result = CommandParser.Parse(line);
            Assert.Equal("GET", result.Command);
            Assert.Equal("user:1", result.Key);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Value);
        }

        [Fact]
        public void TestInValidCommandToMany()
        {
            var line = "GET user:1 data tada";
            var result = CommandParser.Parse(line);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Command);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Key);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Value);
        }

        [Fact]
        public void TestInValidCommandOne()
        {
            var line = "SET";
            var result = CommandParser.Parse(line);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Command);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Key);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Value);
        }

        [Fact]
        public void TestInValidSetMissValue()
        {
            var line = "SET user:1";
            var result = CommandParser.Parse(line);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Command);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Key);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Value);
        }

        [Fact]
        public void TestInValidGetUnnecessaryValue()
        {
            var line = "GET user:1 asd";
            var result = CommandParser.Parse(line);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Command);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Key);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Value);
        }

        [Fact]
        public void TestInValidDeleteUnnecessaryValue()
        {
            var line = "DELETE user:1 asd";
            var result = CommandParser.Parse(line);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Command);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Key);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Value);
        }

        [Fact]
        public void TestValidCommandWithSpace()
        {
            var line = "   GET   user:1  ";
            var result = CommandParser.Parse(line);
            Assert.Equal("GET", result.Command);
            Assert.Equal("user:1", result.Key);
            Assert.Equal(ReadOnlySpan<char>.Empty, result.Value);
        }
    }
}
