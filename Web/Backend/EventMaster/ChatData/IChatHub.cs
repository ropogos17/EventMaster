namespace EventMaster.ChatData
{
    /// <summary>
    /// Interface for chat client.
    /// </summary>
    public interface IChatClient
    {
        /// <summary>
        /// Receive message from the server.
        /// </summary>
        /// <param name="message">Message to be received.</param>
        /// <returns>Task representing the asynchronous operation.</returns>
        Task ReceiveMessage(string message);

        /// <summary>
        /// Send message to the server.
        /// </summary>
        /// <param name="message">Message to be sent.</param>
        /// <returns>Task representing the asynchronous operation.</returns>
        Task SendMessage(string message);
    }
}
