// Holden Ernest - 12/26/2026 - Client for connecting to server. 

using System;
using System.Net;
using System.Net.Quic;
using System.Net.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AdvNetwork;

public class Client {
    public Client() {
        
    }

    public async void Connect() {
        Main();
    }

    public async void Main() {
        if (!QuicConnection.IsSupported)
        {
            Console.WriteLine("QUIC is not supported, check for presence of libmsquic and support of TLS 1.3.");
            return;
        }

        // This represents the minimal configuration necessary to open a connection.
        var clientConnectionOptions = new QuicClientConnectionOptions
        {
            // End point of the server to connect to.
            RemoteEndPoint = new IPEndPoint(IPAddress.Loopback, Server.port),

            // Used to abort stream if it's not properly closed by the user.
            // See https://www.rfc-editor.org/rfc/rfc9000#section-20.2
            DefaultStreamErrorCode = 0x0A, // Protocol-dependent error code.

            // Used to close the connection if it's not done by the user.
            // See https://www.rfc-editor.org/rfc/rfc9000#section-20.2
            DefaultCloseErrorCode = 0x0B, // Protocol-dependent error code.

            // Optionally set limits for inbound streams.
            MaxInboundUnidirectionalStreams = 10,
            MaxInboundBidirectionalStreams = 100,

            // Same options as for client side SslStream.
            ClientAuthenticationOptions = new SslClientAuthenticationOptions
            {
                // List of supported application protocols.
                ApplicationProtocols = [new SslApplicationProtocol(Server.protocolName)],
                // The name of the server the client is trying to connect to. Used for server certificate validation.
                TargetHost = ""
            }
        };

        // Initialize, configure and connect to the server.
        var connection = await QuicConnection.ConnectAsync(clientConnectionOptions);

        Console.WriteLine($"Connected {connection.LocalEndPoint} --> {connection.RemoteEndPoint}");

        // Open a bidirectional (can both read and write) outbound stream.
        // Opening a stream reserves it but does not notify the peer or send any data. If you don't send data, the peer
        // won't be informed about the stream, which can cause AcceptInboundStreamAsync() to hang. To avoid this, ensure
        // you send data on the stream to properly initiate communication.
        var outgoingStream = await connection.OpenOutboundStreamAsync(QuicStreamType.Bidirectional);

        // Work with the outgoing stream ...

        // To accept any stream on a client connection, at least one of MaxInboundBidirectionalStreams or MaxInboundUnidirectionalStreams of QuicConnectionOptions must be set.
        while (true)
        {
            // Accept an inbound stream.
            var incomingStream = await connection.AcceptInboundStreamAsync();

            // Work with the incoming stream ...
        }

        // Close the connection with the custom code.
        await connection.CloseAsync(0x0C);

        // Dispose the connection.
        await connection.DisposeAsync();
    }

}