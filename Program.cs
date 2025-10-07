using ClientApp.Model;
using ClientApp.View;
using ClientApp.Controller;

namespace ClientApp
{
    class Program
    {
        static void Main()
        {
            ConsoleView view = new ConsoleView();
            ChatClient chatClient = new ChatClient();
            ClientController controller = new ClientController(view, chatClient);

            string ip = "127.0.0.1"; // fixed localhost
            int port = 8888;         // same as server

            controller.Start(ip, port);
        }
    }
}
