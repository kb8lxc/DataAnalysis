using System.Text;

namespace DataAnalysis;
//header:
// = (3D) 1 byte
//plate: 11 bytes
//padding:  72 bytes
//guid: 32 bytes

public static class Utilities
{
  public static FileData ExtractData(byte[] data)
  {
    FileData fileData = new();
    var startIndex = GetStartIndex(data);
    if (startIndex >= 0) { 
    fileData.Plate = ExtractPlate(data, startIndex);
    fileData.ScanId = ExtractScanId(data, startIndex + 100);
    var jpegStart = GetJpegStartEndIndex(data);
    var jpegEnd = GetJpegStartEndIndex(data, true);
    if (jpegEnd>=0 && jpegStart >= 0 && jpegEnd > jpegStart)
    {
      fileData.ImageData = data[jpegStart..jpegEnd];
    }
    
    // fileData.JsonData = ExtractJson(data);
    //if (fileData.ImageData?.Length > 0)
    //{
    //  File.WriteAllBytes($"{fileData.ScanId}.jpg", fileData.ImageData);
    //}
    }
    return fileData;
  }
  private static string ExtractJson(byte[] data) {
    byte[] header = [0x8C, 0x00,0x00,0x00];
    byte[] footer = [0x08, 0x04, 0x00, 0x00];
    var start = 0;
    var end = 0;
    for (var x = 0; x < data.Length; x++)
    {
      if (data[x] == header[0] && data[x + 1] == header[1] && data[x+2] == header[2] && data[x+3] == header[3])
      {
        start= x;
      }
      if (data[x] == footer[0] && data[x + 1] == footer[1] && data[x + 2] == footer[2] && data[x + 3] == footer[3])
      {
        end = x;
      }
    }
    var json = Encoding.ASCII.GetString(data, start+1, end-start-1).Replace("\0","");
    return json;
  }
  private static string ExtractPlate(byte[] data, long startIndex)
  {
    var plate = Encoding.ASCII.GetString(data, (int)startIndex + 1, 11);
    return plate.Replace("\0", ""); //Strip the nulls
  }

  private static string ExtractScanId(byte[] data, long startIndex)
  {
    var plate = Encoding.ASCII.GetString(data, (int)startIndex, 32);
    return plate.Replace("\0", ""); //Strip the nulls
  }
  private static int GetJpegStartEndIndex(byte[] data, bool end = false )
  {
    byte[] header = [0xFF, 0xD8];
    if (end)
    {
      header[1] = 0xD9;
    }
    for (var x = 0; x < data.Length; x++)
    {
      if (data[x] == header[0] && data[x + 1] == header[1])
      {
        return x;
      }
    }

    return -1;

  }

  private static long GetStartIndex(byte[] data, byte i = 0x3D)
  {

    for (var x = 0; x < data.Length; x++)
    {
      if (data[x] == i)
      {
        return x;
      }
    }
    return -1;
  }
}
