using Servers;
using Servers.Interface;
using System.Net.Sockets;

namespace Chat.Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string stIP = "127.0.0.1";
            int iPort = 1024;

            ITransport transport = new TcpTransport();
            IChatClient client = new ChatClient(transport);

            try
            {
                await client.ConnectAsync(stIP, iPort);

                Console.WriteLine("Подключение к серверу установлено.");
                Console.WriteLine("Введите сообщение. Для выхода напишите /exit");

                Task receiveTask = ReceiveMessagesAsync();

                while (true)
                {
                    string message = Console.ReadLine();

                    if (message == "/exit")
                        break;
                    

                    if (string.IsNullOrEmpty(message))
                        continue;
                    

                    await client.SendAsync(message);
                }

                await client.DisconnectAsync();
                await receiveTask;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            async Task ReceiveMessagesAsync()
            {
                try
                {
                    while (true)
                    {
                        string message = await client.ReceiveAsync();

                        if (message == string.Empty)
                            break;
                        
                        Console.WriteLine("Собеседник: " + message);
                    }
                }
                catch
                {
                    Console.WriteLine("Соединение закрыто.");
                }
            }


        }
    }
}