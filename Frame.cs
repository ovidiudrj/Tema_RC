public class Frame
{
    public bool IsToken { get; set; }
    public bool IsBusy { get; set; }
    public int SourceId { get; set; }
    public int DestinationId { get; set; }
    public string Payload { get; set; }
    public string FCS { get; set; }
    public bool Acknowledged { get; set; }
}