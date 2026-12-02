namespace LoadMonitor.Core.Models;

public class LoadSample
{
    public long Id { get; set; }
    public string Profile { get; set; } = "";
    public int Sequence { get; set; }
    public DateTime Timestamp { get; set; }
    public double PowerW { get; set; }
}
