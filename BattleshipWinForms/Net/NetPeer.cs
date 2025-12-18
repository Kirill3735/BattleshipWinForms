using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace BattleshipWinForms.Net
{
    public sealed class NetPeer : IDisposable
    {
        public event Action<string> LineReceived;
        public event Action<string> Disconnected;

        public bool IsHost { get; private set; }
        public bool IsConnected { get { return _stream != null; } }

        private TcpListener _listener;
        private TcpClient _client;
        private StreamReader _reader;
        private StreamWriter _writer;
        private NetworkStream _stream;
        private Task _readerTask;
        private volatile bool _stop;

        public async Task HostAsync(int port)
        {
            Dispose();
            IsHost = true;
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
            _client = await _listener.AcceptTcpClientAsync().ConfigureAwait(false);
            SetupStreams();
            StartReader();
            await SendAsync("HELLO").ConfigureAwait(false);
        }

        public async Task JoinAsync(string host, int port)
        {
            Dispose();
            IsHost = false;
            _client = new TcpClient();
            await _client.ConnectAsync(host, port).ConfigureAwait(false);
            SetupStreams();
            StartReader();
            await SendAsync("HELLO").ConfigureAwait(false);
        }

        public async Task SendAsync(string line)
        {
            if (_writer == null) throw new InvalidOperationException("Not connected");
            try
            {
                await _writer.WriteLineAsync(line).ConfigureAwait(false);
                await _writer.FlushAsync().ConfigureAwait(false);
            }
            catch
            {
                RaiseDisconnected("Send failed");
                Dispose();
            }
        }

        private void SetupStreams()
        {
            _stream = _client.GetStream();
            _reader = new StreamReader(_stream, Encoding.UTF8);
            _writer = new StreamWriter(_stream, Encoding.UTF8) { AutoFlush = true };
        }

        private void StartReader()
        {
            _stop = false;
            _readerTask = Task.Run(async () =>
            {
                try
                {
                    string line;
                    while (!_stop && _reader != null && (line = await _reader.ReadLineAsync().ConfigureAwait(false)) != null)
                    {
                        var h = LineReceived;
                        if (h != null) h(line.Trim());
                    }
                }
                catch { }
                finally
                {
                    if (!_stop) RaiseDisconnected("Remote closed");
                }
            });
        }

        private void RaiseDisconnected(string reason)
        {
            var h = Disconnected;
            if (h != null) h(reason);
        }

        public void Dispose()
        {
            _stop = true;
            try { if (_stream != null) _stream.Close(); } catch { }
            try { if (_reader != null) _reader.Dispose(); } catch { }
            try { if (_writer != null) _writer.Dispose(); } catch { }
            try { if (_client != null) _client.Close(); } catch { }
            try { if (_listener != null) _listener.Stop(); } catch { }
            _stream = null; _reader = null; _writer = null; _client = null; _listener = null;
        }
    }
}