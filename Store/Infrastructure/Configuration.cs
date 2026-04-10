using System.Net;
using System.Text.Json;

namespace Store.Infrastructure
{
    internal class Configuration
    {
        public IPAddress Host { get; set; }
        public int Port { get; set; }
        public static Configuration Load()
        {
            Configuration config;
            var fileName = "./config.json";
            var path = Path.GetFullPath(fileName);
            using (var reader = new StreamReader(path))
            {
                var jsonContent = reader.ReadToEnd();
                var options = new JsonSerializerOptions();
                options.Converters.Add(new IpAddressConverter());
                config = JsonSerializer.Deserialize<Configuration>(jsonContent, options);
            }
            return config;
        }
    }
}
