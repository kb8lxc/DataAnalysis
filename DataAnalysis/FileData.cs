using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAnalysis;

public class FileData
{
  public string Plate { get; set; }
  public string ScanId { get; set; }
  /// <summary>
  /// Gets or sets the image data.
  /// </summary>
  /// <value>
  /// The image data in JPEG format
  /// </value>
  public byte[] ImageData { get; set; }
  public string JsonData { get; set; }
}
