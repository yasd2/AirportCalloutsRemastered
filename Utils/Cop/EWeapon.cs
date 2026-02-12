using static AirportCalloutsRemastered.Utils.Weapon;

namespace AirportCalloutsRemastered.Utils;

internal static class Weapon
{
    internal static void GiveWeapon(this Ped ped, EWeapon weapon)
    {
        if (!ped) return;

        ped.Inventory.GiveNewWeapon(EWeaponExtensions.GetWeaponName(weapon), 900, true);
    }

    internal static void GiveWeapon(this Ped ped, string weapon)
    {
        if (!new Model(weapon).IsValid)
        {
            Helper.Log("Error giving ped weapon: Model is invalid!");
            return;
        }
        
        if (!ped) return;

        ped.Inventory.GiveNewWeapon(weapon, 900, true);
    }

    internal enum EWeapon
    {
        // Melee
        Dagger,
        Bat,
        Bottle,
        Crowbar,
        Unarmed,
        Flashlight,
        GolfClub,
        Hammer,
        Hatchet,
        Knuckle,
        Knife,
        Machete,
        Switchblade,
        Nightstick,
        Wrench,
        BattleAxe,
        PoolCue,
        StoneHatchet,
        CandyCane,
        StunRod,

        // Handguns
        Pistol,
        PistolMk2,
        CombatPistol,
        APPistol,
        StunGun,
        Pistol50,
        SNSPistol,
        SNSPistolMk2,
        HeavyPistol,
        VintagePistol,
        FlareGun,
        MarksmanPistol,
        Revolver,
        RevolverMk2,
        DoubleAction,
        RayPistol,
        CeramicPistol,
        NavyRevolver,
        GadgetPistol,
        StunGunMP,
        PistolXM3,

        // SMG
        MicroSMG,
        SMG,
        SMGMk2,
        AssaultSMG,
        CombatPDW,
        MachinePistol,
        MiniSMG,
        RayCarbine,
        TecPistol,

        // Shotguns
        PumpShotgun,
        PumpShotgunMk2,
        SawnOffShotgun,
        AssaultShotgun,
        BullpupShotgun,
        HeavyShotgun,
        DBShotgun,
        AutoShotgun,
        CombatShotgun,

        // Assault Rifles
        AssaultRifle,
        AssaultRifleMk2,
        CarbineRifle,
        CarbineRifleMk2,
        AdvancedRifle,
        SpecialCarbine,
        SpecialCarbineMk2,
        BullpupRifle,
        BullpupRifleMk2,
        CompactRifle,
        MilitaryRifle,
        HeavyRifle,
        TacticalRifle,

        // Light Machine Guns
        MG,
        CombatMG,
        CombatMGMk2,
        Gusenberg,

        // Sniper Rifles
        SniperRifle,
        HeavySniper,
        HeavySniperMk2,
        MarksmanRifle,
        MarksmanRifleMk2,
        PrecisionRifle,
        Musket,

        // Heavy Weapons
        RPG,
        GrenadeLauncher,
        GrenadeLauncherSmoke,
        Minigun,
        Firework,
        Railgun,
        HomingLauncher,
        CompactLauncher,
        RayMinigun,
        EMPLauncher,
        RailgunXM3,

        // Throwables
        Grenade,
        BZGas,
        Molotov,
        StickyBomb,
        ProxMine,
        Snowball,
        PipeBomb,
        Ball,
        SmokeGrenade,
        Flare,
        AcidPackage,

        // Miscellaneous
        PetrolCan,
        Parachute,
        FireExtinguisher,
        HazardCan,
        FertilizerCan
    }
}

internal static class EWeaponExtensions
{
    public static string GetWeaponName(this EWeapon weapon)
    {
        return weapon switch
        {
            // Melee
            EWeapon.Dagger => "weapon_dagger",
            EWeapon.Bat => "weapon_bat",
            EWeapon.Bottle => "weapon_bottle",
            EWeapon.Crowbar => "weapon_crowbar",
            EWeapon.Unarmed => "weapon_unarmed",
            EWeapon.Flashlight => "weapon_flashlight",
            EWeapon.GolfClub => "weapon_golfclub",
            EWeapon.Hammer => "weapon_hammer",
            EWeapon.Hatchet => "weapon_hatchet",
            EWeapon.Knuckle => "weapon_knuckle",
            EWeapon.Knife => "weapon_knife",
            EWeapon.Machete => "weapon_machete",
            EWeapon.Switchblade => "weapon_switchblade",
            EWeapon.Nightstick => "weapon_nightstick",
            EWeapon.Wrench => "weapon_wrench",
            EWeapon.BattleAxe => "weapon_battleaxe",
            EWeapon.PoolCue => "weapon_poolcue",
            EWeapon.StoneHatchet => "weapon_stone_hatchet",
            EWeapon.CandyCane => "weapon_candycane",
            EWeapon.StunRod => "weapon_stunrod",

            // Handguns
            EWeapon.Pistol => "weapon_pistol",
            EWeapon.PistolMk2 => "weapon_pistol_mk2",
            EWeapon.CombatPistol => "weapon_combatpistol",
            EWeapon.APPistol => "weapon_appistol",
            EWeapon.StunGun => "weapon_stungun",
            EWeapon.Pistol50 => "weapon_pistol50",
            EWeapon.SNSPistol => "weapon_snspistol",
            EWeapon.SNSPistolMk2 => "weapon_snspistol_mk2",
            EWeapon.HeavyPistol => "weapon_heavypistol",
            EWeapon.VintagePistol => "weapon_vintagepistol",
            EWeapon.FlareGun => "weapon_flaregun",
            EWeapon.MarksmanPistol => "weapon_marksmanpistol",
            EWeapon.Revolver => "weapon_revolver",
            EWeapon.RevolverMk2 => "weapon_revolver_mk2",
            EWeapon.DoubleAction => "weapon_doubleaction",
            EWeapon.RayPistol => "weapon_raypistol",
            EWeapon.CeramicPistol => "weapon_ceramicpistol",
            EWeapon.NavyRevolver => "weapon_navyrevolver",
            EWeapon.GadgetPistol => "weapon_gadgetpistol",
            EWeapon.StunGunMP => "weapon_stungun_mp",
            EWeapon.PistolXM3 => "weapon_pistolxm3",

            // SMG
            EWeapon.MicroSMG => "weapon_microsmg",
            EWeapon.SMG => "weapon_smg",
            EWeapon.SMGMk2 => "weapon_smg_mk2",
            EWeapon.AssaultSMG => "weapon_assaultsmg",
            EWeapon.CombatPDW => "weapon_combatpdw",
            EWeapon.MachinePistol => "weapon_machinepistol",
            EWeapon.MiniSMG => "weapon_minismg",
            EWeapon.RayCarbine => "weapon_raycarbine",
            EWeapon.TecPistol => "weapon_tecpistol",

            // Shotguns
            EWeapon.PumpShotgun => "weapon_pumpshotgun",
            EWeapon.PumpShotgunMk2 => "weapon_pumpshotgun_mk2",
            EWeapon.SawnOffShotgun => "weapon_sawnoffshotgun",
            EWeapon.AssaultShotgun => "weapon_assaultshotgun",
            EWeapon.BullpupShotgun => "weapon_bullpupshotgun",
            EWeapon.HeavyShotgun => "weapon_heavyshotgun",
            EWeapon.DBShotgun => "weapon_dbshotgun",
            EWeapon.AutoShotgun => "weapon_autoshotgun",
            EWeapon.CombatShotgun => "weapon_combatshotgun",

            // Assault Rifles
            EWeapon.AssaultRifle => "weapon_assaultrifle",
            EWeapon.AssaultRifleMk2 => "weapon_assaultrifle_mk2",
            EWeapon.CarbineRifle => "weapon_carbinerifle",
            EWeapon.CarbineRifleMk2 => "weapon_carbinerifle_mk2",
            EWeapon.AdvancedRifle => "weapon_advancedrifle",
            EWeapon.SpecialCarbine => "weapon_specialcarbine",
            EWeapon.SpecialCarbineMk2 => "weapon_specialcarbine_mk2",
            EWeapon.BullpupRifle => "weapon_bullpuprifle",
            EWeapon.BullpupRifleMk2 => "weapon_bullpuprifle_mk2",
            EWeapon.CompactRifle => "weapon_compactrifle",
            EWeapon.MilitaryRifle => "weapon_militaryrifle",
            EWeapon.HeavyRifle => "weapon_heavyrifle",
            EWeapon.TacticalRifle => "weapon_tacticalrifle",

            // Light Machine Guns
            EWeapon.MG => "weapon_mg",
            EWeapon.CombatMG => "weapon_combatmg",
            EWeapon.CombatMGMk2 => "weapon_combatmg_mk2",
            EWeapon.Gusenberg => "weapon_gusenberg",

            // Sniper Rifles
            EWeapon.SniperRifle => "weapon_sniperrifle",
            EWeapon.HeavySniper => "weapon_heavysniper",
            EWeapon.HeavySniperMk2 => "weapon_heavysniper_mk2",
            EWeapon.MarksmanRifle => "weapon_marksmanrifle",
            EWeapon.MarksmanRifleMk2 => "weapon_marksmanrifle_mk2",
            EWeapon.PrecisionRifle => "weapon_precisionrifle",
            EWeapon.Musket => "weapon_musket",

            // Heavy Weapons
            EWeapon.RPG => "weapon_rpg",
            EWeapon.GrenadeLauncher => "weapon_grenadelauncher",
            EWeapon.GrenadeLauncherSmoke => "weapon_grenadelauncher_smoke",
            EWeapon.Minigun => "weapon_minigun",
            EWeapon.Firework => "weapon_firework",
            EWeapon.Railgun => "weapon_railgun",
            EWeapon.HomingLauncher => "weapon_hominglauncher",
            EWeapon.CompactLauncher => "weapon_compactlauncher",
            EWeapon.RayMinigun => "weapon_rayminigun",
            EWeapon.EMPLauncher => "weapon_emplauncher",
            EWeapon.RailgunXM3 => "weapon_railgunxm3",

            // Throwables
            EWeapon.Grenade => "weapon_grenade",
            EWeapon.BZGas => "weapon_bzgas",
            EWeapon.Molotov => "weapon_molotov",
            EWeapon.StickyBomb => "weapon_stickybomb",
            EWeapon.ProxMine => "weapon_proxmine",
            EWeapon.Snowball => "weapon_snowball",
            EWeapon.PipeBomb => "weapon_pipebomb",
            EWeapon.Ball => "weapon_ball",
            EWeapon.SmokeGrenade => "weapon_smokegrenade",
            EWeapon.Flare => "weapon_flare",
            EWeapon.AcidPackage => "weapon_acidpackage",

            // Miscellaneous
            EWeapon.PetrolCan => "weapon_petrolcan",
            EWeapon.Parachute => "gadget_parachute",
            EWeapon.FireExtinguisher => "weapon_fireextinguisher",
            EWeapon.HazardCan => "weapon_hazardcan",
            EWeapon.FertilizerCan => "weapon_fertilizercan",

            _ => throw new ArgumentOutOfRangeException(nameof(weapon), weapon, null)
        };
    }
}
