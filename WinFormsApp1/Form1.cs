
using DataAnalysis;
using System.Text.Json;

namespace WinFormsApp1
{
  public partial class Form1 : Form
  {
    public Form1()
    {
      InitializeComponent();
      // Subscribe to the event
      client.DataReceived += (sender, data) =>
      {
        // Print the received binary data (this is just a sample)
        var extractedData = Utilities.ExtractData(data);
        pictureBox1.Image = new Bitmap(new MemoryStream(extractedData.ImageData));
        UpdateTextBox(txtPlateData, extractedData.Plate);
        UpdateTextBox(txtScanId, extractedData.ScanId);

        //extractedData.ImageData = null;
        //var json = JsonSerializer.Serialize(extractedData);
        //Console.WriteLine("Data received : \n" + json);
      };

      // Connect to the specified host and port
      //string host = "66.37.254.212";  // Replace with your server IP
      string host = "66.37.254.213";  // Replace with your server IP
      int port = 5001;                // Replace with your server port
      client.Connect(host, port);
    }
    DataStreamClient client = new();
    private void UpdateTextBox(TextBox txtBox, string text)
    {
      if (txtBox.InvokeRequired)
      {
        // If the call is from a different thread, marshal it back to the UI thread
        txtBox.Invoke(new Action(() => txtBox.Text = text));
      }
      else
      {
        // Update directly if on the UI thread
        txtBox.Text = text;
      }
    }
    protected override void OnLoad(EventArgs e)
    {
      base.OnLoad(e);



    }
  }
}
