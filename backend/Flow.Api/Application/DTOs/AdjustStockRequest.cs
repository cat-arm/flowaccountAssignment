namespace Flow.Api.Application.DTOs;

public class AdjustStockRequest
{
    public int Delta { get; set; }
    public string Reason { get; set; } = string.Empty;
}

