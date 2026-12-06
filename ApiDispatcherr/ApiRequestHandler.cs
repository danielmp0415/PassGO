using NServiceBus;
using System.Net.Http;
using System.Text;

public class ApiRequestHandler : IHandleMessages<ApiRequestCommand>
{
    static readonly HttpClient client = new();

    static readonly HttpClient httpClient = new();

    public async Task Handle(ApiRequestCommand message, IMessageHandlerContext context)
    {
        var request = new HttpRequestMessage(new HttpMethod(message.Method), message.Url);

        if (message.Method != "GET" && !string.IsNullOrEmpty(message.BodyJson))
        {
            request.Content = new StringContent(message.BodyJson, Encoding.UTF8, "application/json");
        }

        try
        {
            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            Console.WriteLine($"✅ {message.Method} a {message.Url} OK.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error al llamar a {message.Url}: {ex.Message}");
            throw; // Para que NServiceBus lo reintente
        }
    }
}
