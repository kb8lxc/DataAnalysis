using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DataAnalysis;

/// <summary>
/// Client for connecting to a TCP data stream and raising events when
/// binary data is received.
/// </summary>
public class DataStreamClient: IDisposable
{
  private TcpClient tcpClient;
  private NetworkStream networkStream;
  private BinaryReader reader;
  private bool disposedValue;

  // Event fired when binary data is received
  /// <summary>
  /// Raised when binary data has been received from the stream.
  /// The event argument is the raw byte array read from the stream.
  /// </summary>
  public event EventHandler<byte[]> DataReceived;

  /// <summary>Initializes a new instance of <see cref="DataStreamClient"/>.</summary>
  public DataStreamClient()
  {
    tcpClient = new TcpClient();
  }

  /// <summary>
  /// Connects to the specified host and port and begins listening
  /// for incoming data on a background thread.
  /// </summary>
  /// <param name="host">The server host name or IP address.</param>
  /// <param name="port">The server port number.</param>
  public void Connect(string host, int port)
  {
    try
    {
      // Connect to the server
      tcpClient.Connect(host, port);
      networkStream = tcpClient.GetStream();
      reader = new BinaryReader(networkStream);

      // Start listening for data in a separate thread
      ThreadPool.QueueUserWorkItem(ListenForData);
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Error connecting: {ex.Message}");
    }
  }

  /// <summary>
  /// Background loop executed on a thread-pool thread that reads
  /// bytes from the network stream and raises the <see cref="DataReceived"/> event.
  /// </summary>
  /// <param name="state">State object supplied by the thread pool (unused).</param>
  private void ListenForData(object state)
  {
    try
    {
      // Continuously listen for data from the stream
      while (tcpClient.Connected)
      {
        // Check if there is any data available to read
        while (networkStream.DataAvailable)
        {
            byte[] data = reader.ReadBytes(1024*64);  // Read 1024 bytes (you can adjust the buffer size)
            OnDataReceived(data);
        }

        // Sleep to avoid busy-waiting
        Thread.Sleep(100);
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Error reading data: {ex.Message}");
    }
  }

  /// <summary>Invokes the <see cref="DataReceived"/> event with the provided data.</summary>
  /// <param name="data">The raw byte array received from the stream.</param>
  protected virtual void OnDataReceived(byte[] data)
  {
    DataReceived?.Invoke(this, data); // Trigger event
  }

  
  /// <summary>
  /// Dispose pattern implementation. Releases managed and unmanaged resources.
  /// </summary>
  /// <param name="disposing">True when called from <see cref="Dispose()"/>.</param>
  protected virtual void Dispose(bool disposing)
  {
    if (!disposedValue)
    {
      if (disposing)
      {
        reader?.Dispose();
        networkStream?.Dispose();
        tcpClient?.Close();
      }
 
      disposedValue = true;
    }
  }   

  /// <summary>Releases resources used by this instance.</summary>
  public void Dispose()
  {
    // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
    Dispose(disposing: true);
    GC.SuppressFinalize(this);
  }
}
