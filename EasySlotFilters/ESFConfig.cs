using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;

namespace EasySlotFilters;

public class ESFConfig
{
    public Dictionary<string, Dictionary<string, string>> Filters { get; init; } = new()
    {
        {
            ItemTpl.SHOTGUN_MP431C_12GA_DOUBLEBARREL,
            new Dictionary<string, string>
            {
                { ItemTpl.BARREL_MP43_12GA_SAWEDOFF_310MM, "mod_barrel" }
            }
        }
    };
}