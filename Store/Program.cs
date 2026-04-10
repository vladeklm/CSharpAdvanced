using System.Net.Http.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Text;
using System.Text.Json;
using Store.Infrastructure;
using System.Threading.Tasks;

namespace Store
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var config = Configuration.Load();
            var server = new TcpServer(config);
            await server.StartAsync();
        }
    }
}
