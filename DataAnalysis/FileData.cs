using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAnalysis;

/// <summary>
/// Represents data extracted from a file stream, including image bytes
/// and associated metadata such as plate and scan identifier.
/// </summary>
public class FileData
{
  /// <summary>Gets or sets the plate identifier read from the file.</summary>
  public string Plate { get; set; }

  /// <summary>Gets or sets the scan identifier for the captured data.</summary>
  public string ScanId { get; set; }

  /// <summary>Gets or sets the raw image bytes extracted from the stream.</summary>
  public byte[] ImageData { get; set; }
  
  /// <summary>Gets or sets any JSON metadata extracted from the file.</summary>
  public string JsonData { get; set; }
}
