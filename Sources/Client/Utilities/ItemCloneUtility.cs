using EFT.InventoryLogic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace SwiftXP.SPT.ShowMeTheMoney.Client.Utilities;

public static class ItemCloneUtility
{
    /// <summary>A throwaway copy used only to ask for a price - it never reaches the profile.</summary>
    public static Item CloneForPricing(this Item item, bool stripChildSlots = false)
    {
        // Always cloned as Item: the game then builds the real class itself, and no other generic version has to exist.
        Item clone = item.CloneItem<Item>(null);
        if (stripChildSlots && Il2.Is(clone, out CompoundItem compoundItem))
            compoundItem.Slots = new Il2CppReferenceArray<Slot>(0);

        return clone;
    }
}
