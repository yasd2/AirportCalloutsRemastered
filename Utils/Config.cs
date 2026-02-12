namespace AirportCalloutsRemastered.Utils;

internal class Config
{
    public static List<string> NudePersonsInMetroStation { get; set; } = [];
    public static List<string> CityCops { get; set; } = [];
    public static List<string> SheriffCops { get; set; } = [];
    public static List<string> BlaineCountyCops { get; set; } = [];

    private const string ConfigPath = "plugins/LSPDFR/AirportCalloutsRemastered.ini";
    private const string SettingsSection = "Settings";

    internal static void Read()
    {
        try
        {
            Helper.Log("Attempt to read config...");
            var ini = new InitializationFile(ConfigPath);

            if (!ini.Exists())
            {
                Helper.Log("ini is missing! Creating one...!");
                CreateDefaultConfig(ini);
            }

            // Load all model lists
            LoadModelList(ini, "NudePersonsInMetroStation", NudePersonsInMetroStation);
            LoadModelList(ini, "CityCops", CityCops);
            LoadModelList(ini, "SheriffCops", SheriffCops);
            LoadModelList(ini, "BlaineCountyCops", BlaineCountyCops);
        }
        catch (Exception e)
        {
            Helper.Log("FATAL ERROR reading ini: " + e);
            Game.DisplayNotification("~r~FATAL ERROR reading ini, see log for more info. ~s~" + e);
        }
    }

    private static void CreateDefaultConfig(InitializationFile ini)
    {
        ini.Create();

        ini.Write(SettingsSection, "NudePersonsInMetroStation",
            "A_F_Y_Beach_01, A_F_M_Beach_01, A_F_Y_Topless_01, A_F_M_FatCult_01");

        ini.Write(SettingsSection, "NudePersonsInMetroStation", "A_F_Y_Beach_01, A_F_M_Beach_01, A_F_Y_Topless_01, A_F_M_FatCult_01");
        ini.Write(SettingsSection, "CityCops", "S_M_Y_Cop_01");
        ini.Write(SettingsSection, "SheriffCops", "S_M_Y_Sheriff_01");
        ini.Write(SettingsSection, "BlaineCountyCops", "S_M_Y_Sheriff_01");

        Helper.Log("Config file created with default values.");
    }

    private static void LoadModelList(InitializationFile ini, string key, List<string> targetList, string defaultValue = "")
    {
        string modelString = ini.ReadString(SettingsSection, key, defaultValue);

        if (string.IsNullOrWhiteSpace(modelString))
            return;

        foreach (string model in modelString.Split(','))
        {
            string trimmedModel = model.Trim();

            if (string.IsNullOrEmpty(trimmedModel))
                continue;

            if (new Model(trimmedModel).IsValid)
                targetList.Add(trimmedModel);
            else
                Helper.Log($"Invalid model in {key}: {trimmedModel}");
        }
    }
}