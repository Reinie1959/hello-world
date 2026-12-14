using JR.Hello_World.Api;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, JR in the World!");

        IMessageProvider provider = new DateTimeInfoProvider();

        string message = provider.GetMessage();
        Console.WriteLine(message);

        Console.ReadLine();
    }
}