namespace EventMaster.Email.Models
{
    /// <summary>
    /// Model representing the contact form data submitted by users.
    /// </summary>
    public class ContactFormModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Message { get; set; }
    }
}