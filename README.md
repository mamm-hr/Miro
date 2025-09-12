# Miro

Utility for mirroring network traffic.

This tool acts as a simple TCP connection broker/hub similar to `ncat --broker --listen`. It accepts multiple clients
and relays any data received from one client to all the other connected clients.

## Usage

```
dotnet run -- --bindAddress 0.0.0.0 --port 9000 [--bufferSize 8192] [--name MiroBroker]
```

When executed on Windows with proper service registration, the application can run as a Windows Service as well as a
console application.

`--name` specifies the Windows service name to use when running as a service. If not provided, `MiroBroker` is used.
