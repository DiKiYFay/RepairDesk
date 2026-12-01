using RepairDesk.Core.Models;

namespace RepairDesk.Core.Services;

/// <summary>Дані в пам'яті та ознака незбережених змін.</summary>
public class Workspace(RepairData data, JsonStorage storage)
{
    public RepairData Data { get; private set; } = data;
    public bool HasChanges { get; private set; }

    public void MarkChanged() => HasChanges = true;

    public void Save()
    {
        storage.Save(Data);
        HasChanges = false;
    }

    public void Reload()
    {
        Data = storage.Load();
        HasChanges = false;
    }
}
