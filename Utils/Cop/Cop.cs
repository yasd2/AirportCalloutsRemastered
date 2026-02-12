using static AirportCalloutsRemastered.Utils.Weapon;

internal class Cop : MCPed
{
    internal Cop(Vector4 position) : base (GetCopModel(), position)
    {
        
    }

    internal Cop(Vector3 position, float heading) : base(GetCopModel(), position, heading)
    {

    }

    internal Cop(Vector3 position, float heading, EWeapon weapon) : base(GetCopModel(), position, heading)
    {
        this.GiveWeapon(weapon);
    }

    internal Cop(Vector4 position, EWeapon weapon) : base(GetCopModel(), position)
    {
        this.GiveWeapon(weapon);
    }

    internal Cop(EZone zone, Vector4 position) : base(GetCopModel(zone), position)
    {

    }

    internal Cop(EZone zone, Vector4 position, EWeapon weapon) : base(GetCopModel(zone), position)
    {
        this.GiveWeapon(weapon);
    }

    public enum EZone
    {
        AutoSelect,
        City,
        SheriffCounty,
        BlaineCounty,
    }

    public static string GetCopModel(EZone zone = EZone.AutoSelect)
    {
        switch (zone)
        {
            case EZone.AutoSelect:
                string currentZone = NativeFunction.Natives.GET_NAME_OF_ZONE<string>(Game.LocalPlayer.Character.Position);

                if (WorldZones.BlaineCountyZones.Contains(currentZone))
                    return Config.BlaineCountyCops.UseRandom();

                else if (WorldZones.LosSantosCountyZones.Contains(currentZone))
                    return Config.SheriffCops.UseRandom();

                else if (WorldZones.LosSantosCityZones.Contains(currentZone))
                    return Config.CityCops.UseRandom();

                else
                    return Config.CityCops.UseRandom();

            case EZone.City:
                return Config.CityCops.UseRandom();

            case EZone.SheriffCounty:
                return Config.SheriffCops.UseRandom();

            case EZone.BlaineCounty:
                return Config.BlaineCountyCops.UseRandom();

            default:
                return Config.CityCops.UseRandom();
        }
    }
    

    public EZone Zone { get; set; }
    //public string Model { get; set; }
    //public LSPD_First_Response.Gender Gender { get; set; } dumme idee, man müsste soviele peds spawnen bis ein weibliches kommt, falls überhaupt ein weibliches definiert ist
    public string WeaponModel { get; set; }
    public EWeapon Weapon { get; set; }



    internal static class WorldZones
    {
        // Blaine County (Norden - Sheriff)
        internal static readonly List<string> BlaineCountyZones =
        [
            "PALETO",
            "PALFOR",
            "PROCOB",
            "PALCOV",
            "MTCHIL",
            "CMSW",
            "MTGORDO",
            "ELGORL",
            "GRAPES",
            "GALFISH",
            "SANDY",
            "ALAMO",
            "SANCHIA",
            "DESRT",
            "SLAB",
            "HARMO",
            "HUMLAB",
            "CCREAK",
            "BRADP",
            "BRADT",
            "CALAFB"
        ];

        // Los Santos County (Außerhalb Stadt - Sheriff)
        internal static readonly List<string> LosSantosCountyZones =
        [
            "NCHU",
            "CHU",
            "TONGVAH",
            "TONGVAV",
            "BHAMCA",
            "BANHAMC",
            "GREATC",
            "RGLEN",
            "BAYTRE",
            "OBSERV",
            "GALLI",
            "TATAMO",
            "PALHIGH",
            "WINDF",
            "ZQ_UAR",
            "JAIL",
            "PALMPOW",
            "LACT",
            "LDAM",
            "LAGO",
            "ZANCUDO",
            "ARMYB",
            "CANNY",
            "MTJOSE",
            "PBLUFF"
        ];

        // Los Santos City (Stadtgebiet - LSPD)
        internal static readonly List<string> LosSantosCityZones =
        [
            "DOWNT",
            "VINE",
            "DTVINE",
            "WVINE",
            "EAST_V",
            "CHIL",
            "HORS",
            "ROCKF",
            "RICHM",
            "BURTON",
            "HAWICK",
            "ALTA",
            "PBOX",
            "TEXTI",
            "SKID",
            "LEGSQU",
            "MOVIE",
            "GOLF",
            "MORN",
            "MIRR",
            "LMESA",
            "MURRI",
            "EBURO",
            "CYPRE",
            "RANCHO",
            "CHAMH",
            "DAVIS",
            "STRAW",
            "LOSPUER",
            "DELSOL",
            "VESP",
            "VCANA",
            "BEACH",
            "DELPE",
            "DELBE",
            "KOREAT",
            "STAD",
            "AIRP",
            "ELYSIAN",
            "TERMINA",
            "BANNING",
            "ZP_ORT",
            "NOOSE"
        ];
    }
}
