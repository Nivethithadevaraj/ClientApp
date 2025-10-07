using System;
using System.Net.Sockets;
using System.Text;
using ChatClientApp.Model;
using ChatClientApp.View;

namespace ChatClientApp.Controller
{
	public class ClientController
	{
		private readonly ConsoleView view;

		public ClientController(ConsoleView view)
		{
			this.view = view;
		}

		public void Start(string serverIp, int port)
		{
			try
			{
				using TcpClient client = new TcpClient(serverIp, port);
				view.ShowInfo("Connected to server");

				NetworkStream stream = client.GetStream();

				while (true)
				{
					string msgText = view.GetInput("Client");
					Message msg = new Message(msgText, "Client");
					byte[] data = Encoding.UTF8.GetBytes(msg.Text);
					stream.Write(data, 0, data.Length);

					if (msg.Text.ToLower() == "exit") break;

					byte[] buffer = new byte[1024];
					int bytesRead = stream.Read(buffer, 0, buffer.Length);
					string reply = Encoding.UTF8.GetString(buffer, 0, bytesRead);
					Message serverMsg = new Message(reply, "Server");
					view.ShowMessage(serverMsg);
				}
			}
			catch (Exception ex)
			{
				view.ShowError(ex.Message);
			}
		}
	}
}
