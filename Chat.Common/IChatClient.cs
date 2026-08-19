namespace Servers.Interface
{
    public interface IChatClient
    {
        Task ConnectAsync(string address, int port);
        Task SendAsync(string message);
        Task<string> ReceiveAsync();
        Task DisconnectAsync();
    }
}
