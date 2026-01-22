// See https://aka.ms/new-console-template for more information
using DataAnalysis;
using System.Text;
using System.Text.Json;



const string basePath = @"~/Development/DataAnalysis/DataAnalysis/";
byte[] file1 = File.ReadAllBytes(Path.Combine(basePath, "file1.dat"));
byte[] file2 = File.ReadAllBytes(Path.Combine(basePath, "file2.dat"));

FileData fData = Utilities.ExtractData(file1);
FileData fData2 = Utilities.ExtractData(file2);


using DataStreamClient client = new();

// Subscribe to the event
client.DataReceived += (sender, data) =>
{
  // Print the received binary data (this is just a sample)
  FileData extractedData = Utilities.ExtractData(data);

  extractedData.ImageData = null;

  string json = JsonSerializer.Serialize(extractedData, new JsonSerializerOptions { DefaultIgnoreCondition= System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull });

  Console.WriteLine("Data received : \n" +  json);
};

// Connect to the specified host and port
//string host = "66.37.254.212";  // Replace with your server IP
string host = "66.37.254.213";  // Replace with your server IP
int port = 5001;                // Replace with your server port
client.Connect(host, port);

// Keep the application running
Console.WriteLine("Press any key to exit...");
Console.ReadKey();

