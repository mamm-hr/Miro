using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public class BrokerService : BackgroundService
{
    private const int MIN_BUFFER_SIZE = 16;
    private const int MAX_BUFFER_SIZE = 65536;

    private readonly ILogger<BrokerService> _logger;
    private readonly IOptions<BrokerOptions> _options;
    private readonly List<TcpClient> _clients = [];
    private readonly object _clientsLock = new();
    private readonly int _bufferSize;

    public BrokerService( ILogger<BrokerService> logger, IOptions<BrokerOptions> options )
    {
        _logger = logger;
        _options = options;
        _bufferSize = Math.Clamp( options.Value.BufferSize, MIN_BUFFER_SIZE, MAX_BUFFER_SIZE );
    }

    protected override async Task ExecuteAsync( CancellationToken stoppingToken )
    {
        var opts = _options.Value;
        var ip = IPAddress.Parse(opts.BindAddress);
        var listener = new TcpListener( ip, opts.Port );
        listener.Start();
        _logger.LogInformation( "Listening on {Address}:{Port}", opts.BindAddress, opts.Port );

        try
        {
            while(!stoppingToken.IsCancellationRequested)
            {
                var client = await listener.AcceptTcpClientAsync(stoppingToken);
                _logger.LogInformation( "Client {Client} connected", client.Client.RemoteEndPoint );
                lock(_clientsLock)
                {
                    _clients.Add( client );
                }
                _ = HandleClientAsync( client, stoppingToken );
            }
        }
        catch(OperationCanceledException) when(stoppingToken.IsCancellationRequested)
        {
            // expected during shutdown
        }
        finally
        {
            try
            {
                try { listener.Stop(); } catch { }
                lock(_clientsLock)
                {
                    foreach(var client in _clients)
                        try { client.Close(); } catch { }
                    _clients.Clear();
                }
            }
            catch(Exception ex)
            {
                _logger.LogError( ex, "Error during shutdown" );
            }
        }
    }

    private async Task HandleClientAsync( TcpClient client, CancellationToken ct )
    {
        var buffer = new byte[_bufferSize];
        var remoteEndPoint = client.Client.RemoteEndPoint;
        try
        {
            using var stream = client.GetStream();
            while(!ct.IsCancellationRequested)
            {
                var read = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length), ct);
                if(read == 0)
                    break;
                await BroadcastAsync( buffer, read, client, ct );
            }
        }
        catch(Exception ex)
        {
            _logger.LogError( ex, "Error with client {Client}", client.Client.RemoteEndPoint );
        }
        finally
        {
            lock(_clientsLock)
            {
                _clients.Remove( client );
            }
            try
            {
                client.Close();
            }
            catch { }
            _logger.LogInformation( "Client {Client} disconnected", remoteEndPoint );
        }
    }

    private async Task BroadcastAsync( byte[] buffer, int count, TcpClient sender, CancellationToken ct )
    {
        TcpClient[] targets;
        lock(_clientsLock)
        {
            targets = _clients.Where( c => c != sender ).ToArray();
        }

        foreach(var client in targets)
        {
            try
            {
                await client.GetStream().WriteAsync( buffer.AsMemory( 0, count ), ct );
            }
            catch(Exception ex)
            {
                _logger.LogError( ex, "Error sending to {Client}", client.Client.RemoteEndPoint );
                lock(_clientsLock)
                {
                    _clients.Remove( client );
                }
                try
                {
                    client.Close();
                }
                catch { }
            }
        }
    }
}
