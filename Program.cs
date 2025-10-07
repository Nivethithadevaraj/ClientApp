using ChatClientApp.View;
using ChatClientApp.Controller;

namespace ChatClientApp
{
    class Program
    {
        static void Main()
        {
            ConsoleView view = new ConsoleView();

            Console.Write("Enter Server IP: ");
            string ip = Console.ReadLine();

            ClientController client = new ClientController(view);
            client.Start(ip, 8888);
        }
    }
}
