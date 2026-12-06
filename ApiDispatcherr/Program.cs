using NServiceBus;
using System.Threading.Tasks;
using System;

class Program
{
    static async Task Main()
    {
        Console.Title = "ApiDispatcher";

        var endpointConfiguration = new EndpointConfiguration("ApiDispatcher");

        var transport = endpointConfiguration.UseTransport<LearningTransport>();
        transport.StorageDirectory(@"C:\NServiceBusQueues");

        endpointConfiguration.UseSerialization<NewtonsoftJsonSerializer>();
        endpointConfiguration.SendFailedMessagesTo("error");

        endpointConfiguration.Recoverability()
            .Immediate(i => i.NumberOfRetries(3))
            .Delayed(d => d.NumberOfRetries(5).TimeIncrease(TimeSpan.FromSeconds(10)));

        var endpointInstance = await Endpoint.Start(endpointConfiguration);
        Console.WriteLine("Dispatcher ejecutándose. Presiona ENTER para salir.");
        Console.ReadLine();
        await endpointInstance.Stop();
    }
}
