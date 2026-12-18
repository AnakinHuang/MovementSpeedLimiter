using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MovementSpeedLimiter.Common.Items;

public abstract class KineticRecycler : ModItem
{
    public override string Texture => "MovementSpeedLimiter/Common/Items/SuperKineticRecycler";
    internal abstract MovementProfileId Profile { get; }

    public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

    public override void SetDefaults()
    {
        Item.width = Item.height = 30;
        Item.maxStack = 1;
        Item.accessory = true;
        Item.hasVanityEffects = true;
        Item.rare = ItemRarityID.Blue;
        Item.value = 0;
    }

    public override void AddRecipes()
    {
        CreateRecipe().AddIngredient(ItemID.StoneBlock, 10).DisableDecraft().Register();
        ConvertFrom<SuperKineticRecycler>();
        ConvertFrom<SuperKineticRecycler2>();
        ConvertFrom<SuperKineticRecycler3>();
        ConvertFrom<SuperKineticRecycler4>();
        ConvertFrom<SuperKineticRecycler5>();
    }

    private void ConvertFrom<T>() where T : ModItem
    {
        int other = ModContent.ItemType<T>();
        if (Type != other)
            CreateRecipe().AddIngredient(other).DisableDecraft().Register();
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        if (Main.gameMenu || Main.dedServ || Main.LocalPlayer is not { active: true } player)
            return;

        var choice = RecyclerSelection.Find(player);
        string key = choice.Multiple ? "Conflict" : "Active";
        string text = Language.GetTextValue("Mods.MovementSpeedLimiter.Recycler." + key, ProfileName(choice.Id));
        tooltips.Add(new TooltipLine(Mod, "ActiveProfile", text));
    }

    internal static string ProfileName(MovementProfileId id) =>
        Language.GetTextValue("Mods.MovementSpeedLimiter.Configs.MovementProfileId." + id + ".Label");
}

public sealed class SuperKineticRecycler : KineticRecycler
{
    internal override MovementProfileId Profile => MovementProfileId.Default;
}

public sealed class SuperKineticRecycler2 : KineticRecycler
{
    internal override MovementProfileId Profile => MovementProfileId.Profile2;
}

public sealed class SuperKineticRecycler3 : KineticRecycler
{
    internal override MovementProfileId Profile => MovementProfileId.Profile3;
}

public sealed class SuperKineticRecycler4 : KineticRecycler
{
    internal override MovementProfileId Profile => MovementProfileId.Profile4;
}

public sealed class SuperKineticRecycler5 : KineticRecycler
{
    internal override MovementProfileId Profile => MovementProfileId.Profile5;
}
