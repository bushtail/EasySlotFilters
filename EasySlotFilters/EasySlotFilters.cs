using System.Reflection;
using System.Text.Json;
using JetBrains.Annotations;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace EasySlotFilters;

[Injectable(TypePriority = OnLoadOrder.TraderRegistration - 1), UsedImplicitly]
public class EasySlotFilters(ModHelper modHelper, TemplateTable templateTable, ISptLogger<EasySlotFilters> logger) : IOnLoad
{
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };
    
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var assembly = Assembly.GetExecutingAssembly();
        
        var path = modHelper.GetAbsolutePathToModFolder(assembly);
        var configPath = $"{path}/config.jsonc";
        
        if (!File.Exists(configPath))
        {
            File.WriteAllText(configPath, JsonSerializer.Serialize(new ESFConfig(), _jsonOptions));
        }
        
        var config = JsonSerializer.Deserialize<ESFConfig>(File.ReadAllText(configPath));
        if (config == null)
        {
            throw new JsonException("Failed to deserialize config.jsonc - delete file and let it re-generate.");
        }

        foreach (var (itemId, slotFilters) in config.Filters)
        {
            ApplyFiltersToItem(itemId, slotFilters);
        }

        return Task.CompletedTask;
    }

    private void ApplyFiltersToItem(string itemId, Dictionary<string, string> slotFilters)
    {
        if (!templateTable.Items.TryGetValue(itemId, out var item))
        {
            return;
        }

        if (item.Properties?.Slots == null)
        {
            logger.LogWithColor($"Slots for item {itemId} not found, skipping filter", ConsoleColor.Yellow);
            return;
        }

        var slotsByName = BuildSlotLookup(item.Properties.Slots);

        foreach (var (itemToAdd, slotName) in slotFilters)
        {
            if (slotsByName.TryGetValue(slotName, out var slot))
            {
                AddFilterToSlot(slot, itemToAdd, slotName);
            }
        }
    }

    private static Dictionary<string, Slot> BuildSlotLookup(IEnumerable<Slot> slots)
    {
        var lookup = new Dictionary<string, Slot>();

        foreach (var slot in slots)
        {
            if (slot.Name != null)
            {
                lookup[slot.Name] = slot;
            }
        }

        return lookup;
    }

    private void AddFilterToSlot(Slot slot, string itemToAdd, string slotName)
    {
        if (slot.Properties?.Filters == null)
        {
            return;
        }

        foreach (var slotPropertyFilter in slot.Properties.Filters)
        {
            if (slotPropertyFilter.Filter == null)
            {
                logger.LogWithColor($"Filter for slot {slotName} not found, skipping filter {itemToAdd}", ConsoleColor.Yellow);
                continue;
            }

            slotPropertyFilter.Filter.Add(itemToAdd);
        }
    }
}