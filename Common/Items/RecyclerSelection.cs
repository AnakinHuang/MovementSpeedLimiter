using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.Default;

namespace MovementSpeedLimiter.Common.Items;

// Count physical items, not equip callbacks. Vanity effects forwarded by another
// mod must not make a single item look like two. No container contents are changed.
internal struct RecyclerSelection
{
    private bool found;
    internal MovementProfileId Id { get; private set; }
    internal bool Multiple { get; private set; }

    private bool Count(Item item)
    {
        if (item == null || item.IsAir || item.ModItem is not KineticRecycler recycler)
            return false;
        Multiple = found || item.stack > 1;
        Id = Multiple ? MovementProfileId.Default : recycler.Profile;
        found = true;
        return Multiple;
    }

    internal static RecyclerSelection Find(Player player)
    {
        RecyclerSelection result = default;
        // Slot 58 is the cursor. Only the current loadout and the Void Vault
        // count, including a closed bag. Other personal banks are storage.
        for (int i = 0; i < 58; i++)
            if (result.Count(player.inventory[i])) return result;
        foreach (Item item in player.bank4.item)
            if (result.Count(item)) return result;
        for (int i = 3; i < 10; i++)
        {
            if (player.armor[i]?.ModItem is KineticRecycler && player.IsItemSlotUnlockedAndUsable(i)
                && result.Count(player.armor[i])) return result;
            if (player.armor[i + 10]?.ModItem is KineticRecycler && player.IsItemSlotUnlockedAndUsable(i + 10)
                && result.Count(player.armor[i + 10])) return result;
        }

        if (!player.TryGetModPlayer(out ModAccessorySlotPlayer slots) || slots.LoadedSlotCount == 0)
            return result;
        using var scope = new Main.CurrentPlayerOverride(player);
        var loader = LoaderManager.Get<AccessorySlotLoader>();
        for (int i = 0; i < slots.LoadedSlotCount; i++)
        {
            var slot = loader.Get(i, player);
            if (slot == null || slot.Type != i || slot.ModSlotPlayer != slots) continue;
            Item functional = slot.FunctionalItem, vanity = slot.VanityItem;
            if ((functional?.ModItem is KineticRecycler || vanity?.ModItem is KineticRecycler)
                && slot.IsEnabled() && (result.Count(functional) || result.Count(vanity))) break;
        }
        return result;
    }
}
