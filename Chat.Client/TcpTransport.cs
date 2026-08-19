using Servers.Interface;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Chat.Client
{
    public class TcpTransport : ITransport
    {
        private Socket? _clientSocket;

        public async Task ConnectAsync(string address, int port)
        {
            // Создаем объект IP-адреса из строки
            IPAddress? ipAddress;
            bool isCorrectAddress = IPAddress.TryParse(address, out ipAddress);

            if (!isCorrectAddress || ipAddress == null)
                throw new Exception("Неверный IP-адрес.");
            
            // Создаем конечную точку: IP + порт
            IPEndPoint ipEndPoint = new IPEndPoint(ipAddress, port);

            // Создаем TCP-сокет клиента
            _clientSocket = new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);

            // Подключаемся к серверу
            await _clientSocket.ConnectAsync(ipEndPoint);
        }

        public async Task SendAsync(string message)
        {
            if (_clientSocket == null)
            {
                throw new Exception("Клиент не подключен к серверу.");
            }

            byte[] data = Encoding.UTF8.GetBytes(message);
            await _clientSocket.SendAsync(data, SocketFlags.None);
        }

        public async Task<string> ReceiveAsync()
        {
            if (_clientSocket == null)
            {
                throw new Exception("Клиент не подключен к серверу.");
            }

            byte[] buffer = new byte[1024];
            int receivedBytes = await _clientSocket.ReceiveAsync(buffer, SocketFlags.None);

            if (receivedBytes == 0)
                return string.Empty;
            

            string message = Encoding.UTF8.GetString(buffer, 0, receivedBytes);
            return message;
        }

        public Task DisconnectAsync()
        {
            if (_clientSocket == null)
                return Task.CompletedTask;
            

            try
            {
                _clientSocket.Shutdown(SocketShutdown.Both);
            }
            catch
            {}

            _clientSocket.Close();
            _clientSocket = null;

            return Task.CompletedTask;
        }
    }

}
