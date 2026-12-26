// Holden Ernest - 12/26/2026 - Server for any connections in game. The idea is that this is available with every game, so localhost servers could be spun up.
//                              But also this could be used seperately at any time

using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Net.Quic;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Reflection.Metadata.Ecma335;

namespace AdvNetwork;

public class Server {
    public static string protocolName = "AdvServer";
    public static int port = 11000;
    private static int maxConnections = 12;

    public Server() {
        
    }
    public async void Run() {
        await Main();
    }

    static async Task Main()
    {   
        if (!QuicListener.IsSupported)
        {
            Console.WriteLine("QUIC is not supported, check for presence of libmsquic and support of TLS 1.3.");
            return;
        }

        X509Certificate2 newCertificate = CreateCert();
        var serverConnectionOptions = new QuicServerConnectionOptions
        {
            DefaultStreamErrorCode = 0x0A,
            DefaultCloseErrorCode = 0x0B,
            MaxInboundBidirectionalStreams = maxConnections,
            MaxInboundUnidirectionalStreams = maxConnections, // I dont believe this should ever be used. But its setup just in case
            ServerAuthenticationOptions = new SslServerAuthenticationOptions
            {
                ApplicationProtocols = [new SslApplicationProtocol(protocolName)],
                ServerCertificate = newCertificate
            }
        };

        // Initialize, configure the listener
        var listener = await QuicListener.ListenAsync(new QuicListenerOptions
        {
            ListenEndPoint = new IPEndPoint(IPAddress.Loopback, port),
            ApplicationProtocols = [new SslApplicationProtocol(protocolName)],
            // Callback to provide options for the incoming connections, it gets called once per each connection.
            ConnectionOptionsCallback = (_, _, _) => ValueTask.FromResult(serverConnectionOptions)
        });

        try {
            while (true)
            {
                // Accept will propagate any exceptions that occurred during the connection establishment,
                // including exceptions thrown from ConnectionOptionsCallback, caused by invalid QuicServerConnectionOptions or TLS handshake failures.
                var connection = await listener.AcceptConnectionAsync();

                // Process the connection...
            }
        } catch (Exception e) {
            Console.WriteLine("SERVER STOPPED: " + e);
        }

        await listener.DisposeAsync();
    }

    private static X509Certificate2 CreateCert() {
        using var ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);

        var req = new CertificateRequest("cn=localhost", ecdsa, HashAlgorithmName.SHA256);

        // Optional: Add Subject Alternative Name (SAN) for modern TLS validation
        var sanBuilder = new SubjectAlternativeNameBuilder();
        sanBuilder.AddDnsName("localhost");
        req.CertificateExtensions.Add(sanBuilder.Build());

        X509Certificate2 newCert = req.CreateSelfSigned(
            DateTimeOffset.UtcNow.AddMinutes(-5), 
            DateTimeOffset.UtcNow.AddYears(1));
        return newCert;
    }

}
