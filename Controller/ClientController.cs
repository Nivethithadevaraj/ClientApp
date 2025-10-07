using ClientApp.Model;
using ClientApp.View;

namespace ClientApp.Controller
{
	public class ClientController
	{
		private readonly ConsoleView view;
		private readonly ChatClient client;

		public ClientController(ConsoleView view, ChatClient client)
		{
			this.view = view;
			this.client = client;
		}

		public void Start(string ip, int port)
		{
			try
			{
				client.Connect(ip, port);
				view.ShowInfo($"Connected to server at {ip}:{port}");

				while (true)
				{
					string msg = view.GetInput("Client");
					client.SendMessage(msg);

					if (msg.ToLower() == "exit") break;

					string reply = client.ReceiveMessage();
					var serverMsg = new Message(reply, "Server");
					view.ShowMessage(serverMsg);

					if (reply.ToLower() == "exit") break;
				}
			}
			catch (Exception ex)
			{
				view.ShowError(ex.Message);
			}
			finally
			{
				client.Close();
				view.ShowInfo("Client disconnected.");
			}
		}
	}
}
