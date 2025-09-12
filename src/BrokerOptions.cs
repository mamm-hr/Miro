public class BrokerOptions
{
    public string BindAddress { get; set; } = "0.0.0.0";
    public int Port { get; set; } = 9000;
    public int BufferSize { get; set; } = 4096;
}
