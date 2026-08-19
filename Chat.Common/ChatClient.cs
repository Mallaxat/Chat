using Servers.Interface;

namespace Servers
{
    public class ChatClient : IChatClient
    {
        private readonly ITransport _transport;

        public ChatClient(ITransport transport)
        {
            _transport = transport;
        }

        public Task ConnectAsync(string address, int port)
        {
            return _transport.ConnectAsync(address, port);
        }

        public Task SendAsync(string message)
        {
            return _transport.SendAsync(message);
        }

        public Task<string> ReceiveAsync()
        {
            return _transport.ReceiveAsync();
        }

        public Task DisconnectAsync()
        {
            return _transport.DisconnectAsync();
        }
    }
}
