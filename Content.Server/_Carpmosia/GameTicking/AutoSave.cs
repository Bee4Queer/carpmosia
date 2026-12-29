using Robust.Shared.ContentPack;
using Robust.Shared.EntitySerialization.Systems;
using Robust.Shared.Map;
using Robust.Shared.Timing;
using Robust.Shared.Utility;

namespace Content.Server.GameTicking;

public sealed partial class ServerGameTicker
{
    private static readonly MapId AutoSaveMapId = new MapId(69420);
    private static readonly int AutoSaveSlots = 5;

    private Timer? _autoSaveTimer;
    private int _autoSaveSlot = 1;

    [Dependency] private SharedMapSystem _map = default!;

    private void InitializeAutoSave()
    {
        _autoSaveTimer = new Timer(300_000, true, TriggerAutoSave);
    }
    private void TriggerAutoSave()
    {
        if (_map.MapExists(AutoSaveMapId))
        {
            var slot = _autoSaveSlot;
            _autoSaveSlot++;
            if (_autoSaveSlot > AutoSaveSlots)
            {
                _autoSaveSlot = 1;
            }
            _loader.TrySaveMap(AutoSaveMapId, new ResPath($"/Maps/AutoSave{slot}.yml"));

            var recentSlotPath = new ResPath($"/Maps/LatestAutoSave.txt");
            _resourceManager.UserData.CreateDir(recentSlotPath.Directory);
            _resourceManager.UserData.WriteAllText(recentSlotPath, $"AutoSave{slot}.yml is the latest");
        }
    }
}
