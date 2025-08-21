using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Udp_FirstServer
{
    class Udp_FirstServer
    {
        static async Task Main(string[] arg)
        {
            int port = 5000;
            using var udpServer = new UdpClient(port);
            Console.WriteLine($"[서버]가 {port} 포트에서 대기중");
            while (true)
            {
                UdpReceiveResult result = await udpServer.ReceiveAsync();
                string message = Encoding.UTF8.GetString(result.Buffer);

                Console.WriteLine($"[서버] 클라이언트{result.RemoteEndPoint} -> {message}");

                string response = $"[서버]가 {message}를 받았습니다";
                if (!string.IsNullOrEmpty(response))
                {
                    byte[] responseData = Encoding.UTF8.GetBytes(response);
                    await udpServer.SendAsync(responseData, responseData.Length, result.RemoteEndPoint);
                }
            }
        }
    }
}