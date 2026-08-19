namespace Server
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string stIP = "127.0.0.1";
            int iPort = 1024;

            ChatServer server = new ChatServer(stIP, iPort);

            try
            {
                await server.StartAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка сервера: " + ex.Message);
            }
        }
    }
}
