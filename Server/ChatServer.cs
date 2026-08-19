using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    public class ChatServer
    {
        private readonly string _address;
        private readonly int _port;
        private Socket? _serverSocket;

        public ChatServer(string address, int port)
        {
            _address = address;
            _port = port;
        }

        public async Task StartAsync()
        {
            // Создаем объект IP-адреса из строки
            IPAddress ipAddress;
            bool isCorrectAddress = IPAddress.TryParse(_address, out ipAddress);

            if (!isCorrectAddress || ipAddress == null)
                throw new Exception("Неверный IP-адрес.");
            

            // Создаем конечную точку: IP + порт
            IPEndPoint ipEndPoint = new IPEndPoint(ipAddress, _port);

            // Создаем TCP-сокет сервера
            _serverSocket = new Socket(AddressFamily.InterNetwork,SocketType.Stream, ProtocolType.Tcp);

            // Привязываем сокет к адресу и порту
            _serverSocket.Bind(ipEndPoint);

            // Сервер начинает слушать подключения
            _serverSocket.Listen(2);

            Console.WriteLine("Сервер запущен.");
            Console.WriteLine("Ожидание первого клиента...");

            Socket client1 = await _serverSocket.AcceptAsync();
            Console.WriteLine("Первый клиент подключен.");

            Console.WriteLine("Ожидание второго клиента...");

            Socket client2 = await _serverSocket.AcceptAsync();
            Console.WriteLine("Второй клиент подключен.");
            Console.WriteLine("Можно общаться.");

            Task firstToSecond = ForwardMessagesAsync(client1, client2);
            Task secondToFirst = ForwardMessagesAsync(client2, client1);

            await Task.WhenAny(firstToSecond, secondToFirst);

            CloseClient(client1);
            CloseClient(client2);

            _serverSocket.Close();

            Console.WriteLine("Один из клиентов отключился. Чат завершен.");
        }

        private async Task ForwardMessagesAsync(Socket sender, Socket receiver)
        {
            byte[] buffer = new byte[1024];

            try
            {
                while (true)
                {
                    int receivedBytes = await sender.ReceiveAsync(buffer, SocketFlags.None);

                    if (receivedBytes == 0)
                        break;
                    
                    await receiver.SendAsync(buffer.AsMemory(0, receivedBytes),SocketFlags.None);
                }
            }
            catch
            {
                // Один из клиентов отключился.
            }
        }

        private void CloseClient(Socket client)
        {
            try
            {
                client.Shutdown(SocketShutdown.Both);
            }
            catch
            {
            }

            client.Close();
        }
    }


}
