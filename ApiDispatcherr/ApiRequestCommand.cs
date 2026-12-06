using NServiceBus;

public class ApiRequestCommand : ICommand
{
    public string Method { get; set; } // GET, POST, PUT, DELETE
    public string Url { get; set; }
    public string BodyJson { get; set; }
}
