using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            using Socket server = new Socket(AddressFamily.InterNetwork,SocketType.Stream, ProtocolType.Tcp);

            int localport = 9090;
            IPAddress localIp = IPAddress.Any;
            IPEndPoint localEP = new IPEndPoint(localIp, localport);
            server.Bind(localEP);

            server.Listen();

            await server.AcceptAsync();

            Socket client = await server.AcceptAsync();

            _ = Task.Run(() => HandleClient(client));
        }

        private static async Task HandleClient(Socket client)
        {
            try
            {
                byte[] buffer = new byte[1024];
                while (true)
                {
                    int bytes = await client.ReceiveAsync(buffer);
                    if (bytes == 0) break;

                    string data = Encoding.UTF8.GetString(buffer, 0, bytes);
                    Console.WriteLine($"Client {client.RemoteEndPoint}, message: {data}");
                    string answer = "Echo: " + data;

                    byte[] answerData = Encoding.UTF8.GetBytes(answer);
                    await client.SendAsync(answerData);
                }
            }
            catch (Exception ex) {

                Console.WriteLine(ex.ToString());
            }

            client.Close();
        }
    }
}
