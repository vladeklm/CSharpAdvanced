using Store.Infrastructure;
using System.Buffers;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Store
{
    internal class TcpServer
    {
        private IPAddress? _host;
        private int _port;
        private Socket _serverSocket;

        public TcpServer(Configuration config)
        {
            _host = config.Host;
            _port = config.Port;
        }

        public async Task StartAsync()
        {
            _serverSocket = new Socket(SocketType.Stream, ProtocolType.Tcp);

            var localEndPoint = new IPEndPoint(_host, _port);

            await Task.Run(() => _serverSocket.Bind(localEndPoint));

            await Task.Run(() => _serverSocket.Listen());

            while (true)
            {
                var clientSocket = await _serverSocket.AcceptAsync();

                await ProcessClientAsync(clientSocket); 
            }
        }

        private async Task ProcessClientAsync(Socket clientSocket)
        {
            try
            {
                const int bufferSize = 1024 * 16; 
                byte[] rentedBuffer = ArrayPool<byte>.Shared.Rent(bufferSize);

                while (true)
                {
                    int bytesRead = await clientSocket.ReceiveAsync(new ArraySegment<byte>(rentedBuffer), SocketFlags.None);

                    if (bytesRead == 0)
                        break; 

                    string message = Encoding.UTF8.GetString(rentedBuffer, 0, bytesRead);
                    Console.WriteLine($"От клиента получено: {message}");

                    await clientSocket.SendAsync(new ArraySegment<byte>(rentedBuffer, 0, bytesRead), SocketFlags.None);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка обработки клиента: " + ex.Message);
            }
            finally
            {
                if (clientSocket != null && clientSocket.Connected)
                {
                    clientSocket.Shutdown(SocketShutdown.Both);
                    clientSocket.Close();
                }
            }
        }


    }
}
