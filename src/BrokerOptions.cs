public class BrokerOptions
{
    public const int MIN_BUFFER_SIZE = 16;
    public const int MAX_BUFFER_SIZE = 65536;
    public string BindAddress { get; set; } = "0.0.0.0";
    public int Port { get; set; } = 9000;
    public int BufferSize { get; set; } = 4096;
}
