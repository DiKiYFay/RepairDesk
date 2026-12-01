namespace RepairDesk.Core.Models;

/// <summary>Усе, що зберігається у файлі repairdesk.json.</summary>
public class RepairData
{
    public List<User> Users { get; set; } = [];
    public List<Ticket> Tickets { get; set; } = [];
}
