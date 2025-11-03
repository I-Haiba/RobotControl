using System.Net.Sockets;
using System.Text;

namespace InventorySystem
{
    public class Robot
    {
        public const int UrscrPort = 30002, DashboardPort = 29999;
        public string IpAddress = "localhost";

        public void SendString(int port, string message)
        {
            using var client = new TcpClient(IpAddress, port);
            using var stream = client.GetStream();
            stream.Write(Encoding.ASCII.GetBytes(message));
        }

        public void SendUrscr(string urscr)
        {
            SendString(DashboardPort, "brake release\n");
            SendString(UrscrPort, urscr);
        }
    }
}