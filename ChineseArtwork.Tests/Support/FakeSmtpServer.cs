using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Channels;

namespace ChineseArtwork.Tests.Support;

public record ReceivedMail(string To, string Body);

/// <summary>只在本機收信、不會真的寄出的 SMTP 伺服器</summary>
public sealed class FakeSmtpServer : IDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly Channel<ReceivedMail> _mails = Channel.CreateUnbounded<ReceivedMail>();

    public FakeSmtpServer()
    {
        _listener.Start();
        _ = AcceptAsync();
    }

    public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

    /// <summary>true 時拒收，用來模擬寄送失敗</summary>
    public bool Rejects { get; set; }

    public int WaitingCount => _mails.Reader.Count;

    public async Task<ReceivedMail> NextAsync()
    {
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        return await _mails.Reader.ReadAsync(limit.Token);
    }

    private async Task AcceptAsync()
    {
        try
        {
            while (true) _ = HandleAsync(await _listener.AcceptTcpClientAsync());
        }
        catch (Exception e) when (e is SocketException or ObjectDisposedException)
        {
            // 測試結束，停止收信
        }
    }

    private async Task HandleAsync(TcpClient client)
    {
        using var _ = client;
        using var reader = new StreamReader(client.GetStream(), Encoding.ASCII);
        await using var writer = new StreamWriter(client.GetStream(), Encoding.ASCII) { AutoFlush = true, NewLine = "\r\n" };
        await writer.WriteLineAsync("220 test");
        var to = "";
        while (await reader.ReadLineAsync() is { } line)
        {
            if (line.StartsWith("RCPT TO:", StringComparison.OrdinalIgnoreCase))
            {
                to = line[8..].Trim(' ', '<', '>');
                await writer.WriteLineAsync(Rejects ? "550 rejected" : "250 OK");
            }
            else if (line == "DATA")
            {
                await writer.WriteLineAsync("354 go");
                var body = new StringBuilder();
                var inBody = false;
                while (await reader.ReadLineAsync() is { } text && text != ".")
                {
                    if (inBody) body.Append(text);
                    else if (text.Length == 0) inBody = true;
                }
                _mails.Writer.TryWrite(new ReceivedMail(to, Encoding.UTF8.GetString(Convert.FromBase64String(body.ToString()))));
                await writer.WriteLineAsync("250 OK");
            }
            else if (line == "QUIT")
            {
                await writer.WriteLineAsync("221 bye");
                return;
            }
            else
            {
                await writer.WriteLineAsync("250 OK");
            }
        }
    }

    public void Dispose() => _listener.Stop();
}
