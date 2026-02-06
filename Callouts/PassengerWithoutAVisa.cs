using AirportCalloutsRemastered.Callouts;
using AirportCalloutsRemastered.Utils;
using LSPD_First_Response.Mod.API;
using LSPD_First_Response.Mod.Callouts;
using Rage;
using System.Drawing;
using System.Windows.Forms;

namespace AirportCallouts.Callouts;

[CalloutInfo("AP.PassengerWithoutAVisa", CalloutProbability.Medium)]
public class PassengerWithoutAVisa : BaseCallout
{
    Ped Suspect, Pilot1, Pilot2, Random;
    Blip Pilot1Blip, SuspectBlip;
    Vector3 SuspectPos, PlanePos, Pilot1Pos, Pilot2Pos, AirbusPos, AirbusDrive;
    Vehicle Plane, Airbus;
    bool talk, talk2, OnScene;
    Vector3 Tourist1pos, Tourist2pos, Tourist3pos, Tourist4pos, Tourist5pos, Tourist6pos, Tourist7pos, Tourist8pos, Tourist9pos, Tourist10pos, Busdriverpos;
    GameFiber GameFiber, GameFiber2;

    public override bool OnBeforeCalloutDisplayed()
    {
        this.Busdriverpos = new Vector3(-1547f, -3215f, 14f);
        this.AirbusPos = new Vector3(-1539f, -3198f, 14f);
        this.PlanePos = new Vector3(-1545.101f, -3173.721f, 1.8f);
        this.SuspectPos = new Vector3(-1547f, -3206f, 14f);
        this.Pilot1Pos = new Vector3(-1546f, -3232f, 14f);
        this.Pilot2Pos = new Vector3(-1546f, -3232f, 16f);
        this.AirbusDrive = new Vector3(-1010f, -2736f, 14f);
        this.Tourist1pos = new Vector3(-1533f, -3199f, 14f);
        this.Tourist2pos = new Vector3(-1533f, -3200f, 14f);
        this.Tourist3pos = new Vector3(-1533f, -3201f, 14f);
        this.Tourist4pos = new Vector3(-1533f, -3202f, 14f);
        this.Tourist5pos = new Vector3(-1533f, -3203f, 14f);
        this.Tourist6pos = new Vector3(-1533f, -3204f, 14f);
        this.Tourist7pos = new Vector3(-1533f, -3205f, 14f);
        this.Tourist8pos = new Vector3(-1533f, -3206f, 14f);
        this.Tourist9pos = new Vector3(-1533f, -3207f, 14f);
        this.Tourist10pos = new Vector3(-1533f, -3208f, 14f);

        this.ShowCalloutAreaBlipBeforeAccepting(this.SuspectPos, 30f);
        this.AddMinimumDistanceCheck(20f, this.SuspectPos);
        this.CalloutMessage = "Suspicious Passenger";
        this.CalloutPosition = this.SuspectPos;
        Functions.PlayScannerAudio("WE_HAVE CRIME_SUSPICIOUS_PERSON IN_05 AREA_LOS_SANTOS_INTERNATIONAL_02");
        
        return base.OnBeforeCalloutDisplayed();
    }

    public override bool OnCalloutAccepted()
    {
        Functions.PlayScannerAudio("RESPOND_CODE_2");
        Suspect = new Ped("ig_josh", this.SuspectPos, 50f);
        //Functions.GetPersonaForPed(this.Suspect);
        //Functions.SetPersonaForPed(this.Suspect, new Persona("Jonathan", "Bouwman", (Gender)0));
        Plane = new Vehicle(("Jet"), this.PlanePos, 150f);
        Pilot1 = new Ped(("s_m_m_pilot_01"), this.Pilot1Pos, 239f);
        Pilot2 = new Ped(("s_m_m_pilot_01"), this.Pilot2Pos, 150f);
        //this.Random = new Ped();
        Game.DisplayNotification("mpaircraft", "rogue", "~r~Airplane~w~ Info:", "~b~Flight KLM0601~w~:", "~b~AMSTERDAM, NL ~w~-~b~LOS SANTOS, SA, US");
        Pilot1.WarpIntoVehicle(this.Plane, -1);
        Pilot2.WarpIntoVehicle(this.Plane, 0);
        Plane.FuelLevel = 0.0f;
        Suspect.IsPersistent = true;
        Pilot1Blip = Pilot1.AttachBlip();
        Pilot1Blip.Color = Color.Purple;
        Pilot1Blip.IsRouteEnabled = true;
        return base.OnCalloutAccepted();
    }

    public override void Process()
    {
        base.Process();

        if (!OnScene && Plane && Player.DistanceTo(Plane) < 30.0)
        {
            this.OnScene = true;
            this.Pilot1.Tasks.LeaveVehicle(this.Plane, LeaveVehicleFlags.LeaveDoorOpen);
            Game.DisplaySubtitle("Talk to the ~b~pilot");
        }
        if (!talk && Pilot1 && Player.DistanceTo(Pilot1) < 3)
        {
            Game.DisplayHelp("Press ~y~Y~w~ to talk to the ~p~Pilot");
            if (Game.IsKeyDown(Keys.Y) && GameFiber == null)
            {
                GameFiber = GameFiber.StartNew(() =>
                {
                    Suspect.Tasks.StandStill(30000);
                    Game.DisplaySubtitle("~b~You:~w~ Hey there, what's the problem? ~g~[1/8]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle("~p~Pilot:~w~ This is very suspicious, ~g~[2/8]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle("~p~Pilot:~w~ he talked about being involved with terrorism on the plane. ~g~[3/8]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle("~b~You:~w~ I'll do a background check, just to be sure. ~g~[4/8]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle($"~p~Pilot:~w~ Thanks, his name is {Functions.GetPersonaForPed(Suspect).FullName}. ~g~[5/8]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle("~b~You:~w~ Ok, thanks. ~g~[6/8]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle($"~b~You:~w~ Dispatch, can I get a 10-27 for {Functions.GetPersonaForPed(Suspect).FullName}. ~g~[7/8]");
                    GameFiber.Wait(4000);
                    Functions.PlayScannerAudio("JOHN_AIRCALL BOUWMAN_AIRCALL IS_AIRCALL A_AIRCALL DUTCH_AIRCALL COP_AIRCALL NOT_AIRCALL WANTED_AIRCALL");
                    Game.DisplaySubtitle($"~g~Dispatch:~w~ ~o~{Functions.GetPersonaForPed(Suspect).FullName} ~w~is a ~b~Dutch cop~w~, not wanted. ~g~[8/8]");
                    GameFiber.Wait(4000);
                    GameFiber.Wait(2000);
                    this.SuspectBlip = new Blip(Suspect);
                    this.SuspectBlip.Color = Color.Orange;
                    this.SuspectBlip.IsRouteEnabled = false;
                    this.talk = true;
                });
            }
        }
        if (!this.talk2 && Player.DistanceTo(Suspect) < 3)
        {
            Game.DisplayHelp($"Press ~y~Y~w~ to talk to ~o~{Functions.GetPersonaForPed(Suspect).FullName}.");

            if (Game.IsKeyDown(Keys.Y) && GameFiber2 == null)
            {
                GameFiber2 = GameFiber.StartNew(() =>
                {
                    this.Suspect.Tasks.StandStill(30000);
                    Game.DisplaySubtitle($"~b~You:~w~ Hi there, you're Mr. {Functions.GetPersonaForPed(Suspect).Surname}, right? ~g~[1/6]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle($"~o~Mr. {Functions.GetPersonaForPed(Suspect).Surname}:~w~ Yes, I'm a police officer. ~g~[2/6]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle("~b~You:~w~ In what way are you involved with terrorism? ~g~[3/6]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle($"~o~Mr. {Functions.GetPersonaForPed(Suspect).Surname}:~w~ I have dealt with terrorism in the Netherlands as a PO, they didn't even tell me about this. ~g~[4/6]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle("~p~You:~w~ Okay, well, next time don't talk about terrorism that loudly okay? ~g~[5/6]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle($"~b~Mr. {Functions.GetPersonaForPed(Suspect).Surname}:~w~ Okay. ~g~[6/6]");
                    this.talk2 = true;
                    Game.DisplayHelp("Handle the situation. Press ~b~End~w~ to end the callout.");

                });
            }
        }


        this.OnEndPressed();
    }

    public override void End()
    {
        Suspect.DismissIfExists();
        Plane.DismissIfExists();
        Pilot1.DismissIfExists();
        Pilot2.DismissIfExists();
        Pilot1Blip.DeleteIfExists();
        SuspectBlip.DeleteIfExists();
        Airbus.DeleteIfExists();

        GameFiber.SafeAbort();
        GameFiber2.SafeAbort();

        base.End();
    }
}
