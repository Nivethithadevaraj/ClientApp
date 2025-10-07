using System.Net.Sockets;
using System.Text;

namespace ClientApp.Model
{
	public class ChatClient
	{
		private TcpClient client;
		private NetworkStream stream;

		public void Connect(string ip, int port)
		{
			client = new TcpClient(ip, port);
			stream = client.GetStream();
		}

		public void SendMessage(string msg)
		{
			byte[] data = Encoding.UTF8.GetBytes(msg);
			stream.Write(data, 0, data.Length);
		}

		public string ReceiveMessage()
		{
			byte[] buffer = new byte[1024];
			int bytesRead = stream.Read(buffer, 0, buffer.Length);
			return Encoding.UTF8.GetString(buffer, 0, bytesRead);
		}

		public void Close()
		{
			stream?.Close();
			client?.Close();
		}
	}
}
