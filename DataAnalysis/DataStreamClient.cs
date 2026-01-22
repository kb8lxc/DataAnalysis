using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DataAnalysis;

public class DataStreamClient: IDisposable
{
  private TcpClient tcpClient;
  private NetworkStream networkStream;
  private BinaryReader reader;
  private bool disposedValue;

  // Event fired when binary data is received
  public event EventHandler<byte[]> DataReceived;

  public DataStreamClient()
  {
    tcpClient = new TcpClient();
  }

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

  // Method to handle the DataReceived event
  protected virtual void OnDataReceived(byte[] data)
  {
    DataReceived?.Invoke(this, data); // Trigger event
  }

  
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

  public void Dispose()
  {
    // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
    Dispose(disposing: true);
    GC.SuppressFinalize(this);
  }
}
