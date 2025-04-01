namespace EventMaster.ChatData
{
    public interface IChatClient
    {
        Task ReceiveMessage(string message);
        Task SendMessage(string message);
    }
}
