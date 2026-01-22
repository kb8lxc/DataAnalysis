using System.Text;

namespace DataAnalysis;
//header:
// = (3D) 1 byte
//plate: 11 bytes
//padding:  72 bytes
//guid: 32 bytes

/// <summary>
/// Helper utilities for extracting structured information from a raw
/// byte stream produced by the data source.
/// </summary>
public static class Utilities
{
  /// <summary>
  /// Extracts a <see cref="FileData"/> instance from the provided raw byte array.
  /// Returns an object populated with plate, scan id and image bytes when found.
  /// </summary>
  /// <param name="data">The raw byte array containing the encoded file data.</param>
  /// <returns>A <see cref="FileData"/> populated with extracted values.</returns>
  public static FileData ExtractData(byte[] data)
  {
    FileData fileData = new();
    long startIndex = GetStartIndex(data);

    if (startIndex >= 0) 
    {
      fileData.Plate = ExtractPlate(data, startIndex);
      fileData.ScanId = ExtractScanId(data, startIndex + 100);

      int jpegStart = GetJpegStartEndIndex(data);
      int jpegEnd = GetJpegStartEndIndex(data, true);

      if (jpegEnd >= 0 && jpegStart >= 0 && jpegEnd > jpegStart)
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

  /// <summary>
  /// Attempts to locate and extract an embedded JSON blob between known header/footer markers.
  /// </summary>
  /// <param name="data">The byte buffer to search.</param>
  /// <returns>The extracted JSON string (may be empty).</returns>
  private static string ExtractJson(byte[] data) 
  {
    byte[] header = [0x8C, 0x00, 0x00, 0x00];
    byte[] footer = [0x08, 0x04, 0x00, 0x00];
    int start = 0;
    int end = 0;

    for (int x = 0; x < data.Length; x++)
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

    string json = Encoding.ASCII.GetString(data, start + 1, end - start - 1).Replace("\0", "");
    return json;
  }

  /// <summary>
  /// Reads the plate string from the buffer at the given start offset.
  /// </summary>
  /// <param name="data">Source buffer.</param>
  /// <param name="startIndex">Offset where plate data begins.</param>
  /// <returns>Plate string with null characters removed.</returns>
  private static string ExtractPlate(byte[] data, long startIndex)
  {
    string plate = Encoding.ASCII.GetString(data, (int)startIndex + 1, 11);
    return plate.Replace("\0", ""); //Strip the nulls
  }

  /// <summary>
  /// Reads the 32-byte scan identifier from the buffer.
  /// </summary>
  /// <param name="data">Source buffer.</param>
  /// <param name="startIndex">Offset of the scan id within the buffer.</param>
  /// <returns>Scan identifier with trailing null characters removed.</returns>
  private static string ExtractScanId(byte[] data, long startIndex)
  {
    string scanId = Encoding.ASCII.GetString(data, (int)startIndex, 32);
    return scanId.Replace("\0", ""); //Strip the nulls
  }
  
  /// <summary>
  /// Finds the start or end marker of an embedded JPEG within the buffer.
  /// </summary>
  /// <param name="data">Source buffer.</param>
  /// <param name="end">If true, search for JPEG end marker (FFD9); otherwise start marker (FFD8).</param>
  /// <returns>Index of the marker or -1 if not found.</returns>
  private static int GetJpegStartEndIndex(byte[] data, bool end = false )
  {
    byte[] header = [0xFF, 0xD8];

    if (end)
    {
      header[1] = 0xD9;
    }

    for (int x = 0; x < data.Length; x++)
    {
      if (data[x] == header[0] && data[x + 1] == header[1])
      {
        return x;
      }
    }

    return -1;
  }

  /// <summary>
  /// Searches for the first occurrence of a marker byte in the buffer.
  /// </summary>
  /// <param name="data">Source buffer.</param>
  /// <param name="i">Marker byte to search for; defaults to 0x3D.</param>
  /// <returns>Index of the marker or -1 if not found.</returns>
  private static long GetStartIndex(byte[] data, byte i = 0x3D)
  {
    for (int x = 0; x < data.Length; x++)
    {
      if (data[x] == i)
      {
        return x;
      }
    }
    return -1;
  }
}
