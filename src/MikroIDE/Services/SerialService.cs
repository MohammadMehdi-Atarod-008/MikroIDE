using System.IO.Ports;
using System.Text;

namespace MikroIDE.Services;

public sealed class SerialService : IDisposable
{
    private SerialPort? _port;
    public bool IsOpen => _port?.IsOpen == true;
    public event EventHandler<string>? DataReceived;
    public event EventHandler<string>? ErrorReceived;

    public void Open(string portName, int baudRate)
    {
        Close();
        var port = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One)
        {
            Encoding = Encoding.UTF8,
            NewLine = "\n",
            ReadTimeout = 500,
            WriteTimeout = 1000,
            DtrEnable = false,
            RtsEnable = false
        };
        port.DataReceived += OnDataReceived;
        port.ErrorReceived += OnSerialError;
        port.Open();
        _port = port;
    }

    private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        try
        {
            var port = (SerialPort)sender;
            var data = port.ReadExisting();
            if (!string.IsNullOrEmpty(data)) DataReceived?.Invoke(this, data);
        }
        catch (Exception ex) { ErrorReceived?.Invoke(this, ex.Message); }
    }

    private void OnSerialError(object sender, SerialErrorReceivedEventArgs e) => ErrorReceived?.Invoke(this, e.EventType.ToString());
    public void SendText(string value) { if (!IsOpen) throw new InvalidOperationException("Serial port is not connected."); _port!.Write(value); }
    public void SendHex(string value)
    {
        var hex = new string(value.Where(c => !char.IsWhiteSpace(c)).ToArray());
        if (hex.Length % 2 != 0) throw new FormatException("HEX data must contain an even number of digits.");
        var bytes = Convert.FromHexString(hex);
        if (!IsOpen) throw new InvalidOperationException("Serial port is not connected.");
        _port!.Write(bytes, 0, bytes.Length);
    }
    public void Close()
    {
        if (_port is null) return;
        try { _port.DataReceived -= OnDataReceived; _port.ErrorReceived -= OnSerialError; if (_port.IsOpen) _port.Close(); }
        finally { _port.Dispose(); _port = null; }
    }
    public void Dispose() => Close();
}
