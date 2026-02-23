public class QuoteRequest
{
    public LoadType LoadType { get; set; }
    public Modality Modality { get; set; }
    public string Origin { get; set; } = "";
    public string Destination { get; set; } = "";
    public string CustomerName { get; set; } = "";
}