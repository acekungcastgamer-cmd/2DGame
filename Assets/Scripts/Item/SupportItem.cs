using UnityEngine;

public enum SupportItemRole
{
    Usable,
    Passive
}

public enum SupportItemEffectType
{
    RestoreHealth,
    AttackBoost,
    StaminaRegenBoost,
    DamageBlock,
    BlessedAmulet,
    WorldMap,
    DimensionalPouch
}

public enum PassiveSupportType
{
    None,
    BlessedAmulet,
    WorldMap,
    DimensionalPouch
}

/// <summary>
/// ไอเท็มช่วยเหลือสำหรับระบบต่อสู้และไอเท็มติดตัว
/// </summary>
[CreateAssetMenu(fileName = "New Support Item", menuName = "Inventory/Support Item")]
public class SupportItem : Item
{
    [Header("Support Item")]
    public SupportItemRole supportRole = SupportItemRole.Usable;
    public SupportItemEffectType effectType = SupportItemEffectType.RestoreHealth;

    [Header("Restore Health")]
    public int healAmount = 20;

    [Header("Attack Boost")]
    public int attackBonus = 5;
    public float attackBoostDuration = 10f;

    [Header("Stamina Regen Boost")]
    public float staminaRegenMultiplier = 1.5f;
    public float staminaRegenDuration = 10f;

    [Header("Damage Block")]
    public int damageBlockCharges = 1;

    public PassiveSupportType PassiveType
    {
        get
        {
            switch (effectType)
            {
                case SupportItemEffectType.BlessedAmulet:
                    return PassiveSupportType.BlessedAmulet;
                case SupportItemEffectType.WorldMap:
                    return PassiveSupportType.WorldMap;
                case SupportItemEffectType.DimensionalPouch:
                    return PassiveSupportType.DimensionalPouch;
                default:
                    return PassiveSupportType.None;
            }
        }
    }

    public bool IsAutoPassiveOnly => supportRole == SupportItemRole.Passive && effectType == SupportItemEffectType.BlessedAmulet;

    public override bool CanUse(Player player)
    {
        if (player == null)
        {
            return false;
        }

        if (IsAutoPassiveOnly)
        {
            Debug.Log($"{itemName} works automatically while carried.");
            return false;
        }

        return true;
    }

    public override bool ShouldConsumeAfterUse(Player player)
    {
        return supportRole == SupportItemRole.Usable;
    }

    public override void OnAddedToInventory(Player player, Inventory inventory)
    {
        if (supportRole != SupportItemRole.Passive || player == null)
        {
            return;
        }

        PlayerSupportItemController controller = player.GetComponent<PlayerSupportItemController>();
        if (controller == null)
        {
            controller = player.gameObject.AddComponent<PlayerSupportItemController>();
        }

        controller.RegisterPassiveItem(this);
    }

    public override void OnRemovedFromInventory(Player player, Inventory inventory)
    {
        if (supportRole != SupportItemRole.Passive || player == null)
        {
            return;
        }

        PlayerSupportItemController controller = player.GetComponent<PlayerSupportItemController>();
        if (controller != null)
        {
            controller.UnregisterPassiveItem(this);
        }
    }

    public override bool Use(Player player)
    {
        if (!CanUse(player))
        {
            return false;
        }

        PlayerSupportItemController controller = player.GetComponent<PlayerSupportItemController>();
        if (controller == null)
        {
            controller = player.gameObject.AddComponent<PlayerSupportItemController>();
        }

        switch (effectType)
        {
            case SupportItemEffectType.RestoreHealth:
                controller.RestoreHealth(healAmount, itemName);
                return true;
            case SupportItemEffectType.AttackBoost:
                controller.ApplyAttackBoost(attackBonus, attackBoostDuration, itemName);
                return true;
            case SupportItemEffectType.StaminaRegenBoost:
                controller.ApplyStaminaRegenBoost(staminaRegenMultiplier, staminaRegenDuration, itemName);
                return true;
            case SupportItemEffectType.DamageBlock:
                controller.AddDamageBlockCharges(damageBlockCharges, itemName);
                return true;
            case SupportItemEffectType.WorldMap:
                return controller.ToggleWorldMapFromItem();
            case SupportItemEffectType.DimensionalPouch:
                return controller.ToggleDimensionalPouch();
            case SupportItemEffectType.BlessedAmulet:
                Debug.Log($"{itemName} works automatically while carried.");
                return false;
            default:
                return base.Use(player);
        }
    }
}