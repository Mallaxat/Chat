namespace Servers.Interface
{
    public interface ITransport
    {
        Task ConnectAsync(string address, int port);
        Task SendAsync(string message);
        Task<string> ReceiveAsync();
        Task DisconnectAsync();
    }
}
