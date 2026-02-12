using System.Reflection;
using AirportCalloutsRemastered.Callouts;

namespace AirportCalloutsRemastered;

public class Main : Plugin
{
    public override void Initialize()
    {
        Functions.OnOnDutyStateChanged += OnOnDutyStateChangedHandler;
        Game.LogTrivial($"[Airport Callouts] Airport Callouts {Assembly.GetExecutingAssembly().GetName().Version} by Jesyx + Yasd has been activated");
        Game.LogTrivial("[Airport Callouts] Go On-Duty by entering a police station!");
        Game.LogTrivial("[Airport Callouts] Questions about this calloutpack can be posted in the MCCallouts discord server");
    }

    public override void Finally() => Game.LogTrivial("AIRPORT CALLOUTS HAS BEEN STOPPED SUCCESFULLY");

    private static void OnOnDutyStateChangedHandler(bool OnDuty)
    {
        if (OnDuty)
        {
            Config.Read();

            Main.RegisterCallouts();
        }
    }
    

    private static void RegisterCallouts()
    {
        Helper.Log("Registering callouts...");

        Functions.RegisterCallout(typeof(PersonWithFirearm));
        Game.LogTrivial("[Airport Callouts] Person With Firearm Callout Has Loaded Up");
        Functions.RegisterCallout(typeof(NudePersonInMetroStation));
        Game.LogTrivial("[Airport Callouts] Nude Person In Metro Callout Has Loaded Up");
        Functions.RegisterCallout(typeof(PrivateAircraftTheft));
        Game.LogTrivial("[Airport Callouts] Dangerous Plane Spotter Has Loaded Up");
        Functions.RegisterCallout(typeof(PlaneSpotter));
        Game.LogTrivial("[Airport Callouts] Plane Spotter (variant 2) Callout Has Loaded Up");
        Functions.RegisterCallout(typeof(DrunkPilot));
        Game.LogTrivial("[Airport Callouts] Possible Intoxicated Pilot Callout Has Loaded Up");
        Functions.RegisterCallout(typeof(PassengerWithoutAVisa));
        Game.LogTrivial("[Airport Callouts] Passenger Behaving Suspicious Callout Has Loaded Up");
        Functions.RegisterCallout(typeof(EmergencyLanding));
        Game.LogTrivial("[Airport Callouts] Emergency Landing Callout Has Loaded Up");
        Functions.RegisterCallout(typeof(WildAnimalOnAirportGrounds));
        Game.LogTrivial("[Airport Callouts] Wild Animal On Airport Grounds Callout Loaded.");

        Game.DisplayNotification("spcityraces", "airport", "~o~Airport~w~Callouts", "By ~b~Jesyx + Yasd", "A Calloutpack for G17 media's LSPDFR");
    }
}
