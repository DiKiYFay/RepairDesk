using System.Text.Json.Serialization;

namespace RepairDesk.Core.Models;

public enum TicketStatus { New, InProgress, WaitingParts, Done, Issued }

public class Ticket
{
    public int Id { get; set; }
    public string Device { get; set; } = "";
    public string Problem { get; set; } = "";
    public string ClientEmail { get; set; } = "";
    public string? MasterEmail { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.New;
    public decimal LaborPrice { get; set; }
    public decimal PartsPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? IssuedAt { get; set; }

    [JsonIgnore]
    public decimal Total => LaborPrice + PartsPrice;
}
