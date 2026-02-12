namespace AirportCalloutsRemastered.Callouts;

[CalloutInfo("AP.PassengerWithoutAVisa", CalloutProbability.Medium)]
public class PassengerWithoutAVisa : BaseCallout
{
    Ped Suspect, Pilot1, Pilot2;
    Blip Pilot1Blip, SuspectBlip;
    Vector3 SuspectPos = new Vector3(-1547f, -3206f, 14f), PlanePos = new Vector3(-1545.101f, -3173.721f, 1.8f),
        Pilot1Pos = new Vector3(-1546f, -3232f, 14f), Pilot2Pos = new Vector3(-1546f, -3232f, 16f);
    Vehicle Plane;
    bool talk, talk2, OnScene;
    GameFiber GameFiber, GameFiber2;

    public override bool OnBeforeCalloutDisplayed()
    {
        CalloutMessage = "Suspicious Passenger";
        CalloutPosition = SuspectPos;

        ShowCalloutAreaBlipBeforeAccepting(SuspectPos, 30f);
        AddMinimumDistanceCheck(20f, SuspectPos);

        Functions.PlayScannerAudio("WE_HAVE CRIME_SUSPICIOUS_PERSON IN_05 AREA_LOS_SANTOS_INTERNATIONAL_02");
        
        return base.OnBeforeCalloutDisplayed();
    }

    public override bool OnCalloutAccepted()
    {
        Functions.PlayScannerAudio("RESPOND_CODE_2");

        Suspect = new Ped("ig_josh", SuspectPos, 50f)
        {
            IsPersistent = true,
            BlockPermanentEvents = true,
        }; 
        Pilot1 = new Ped("s_m_m_pilot_01", Pilot1Pos, 239f)
        {
            IsPersistent = true,
            BlockPermanentEvents = true,
        };
        Pilot2 = new Ped("s_m_m_pilot_01", Pilot2Pos, 150f)
        {
            IsPersistent = true,
            BlockPermanentEvents = true,
        };

        Plane = new Vehicle("Jet", PlanePos, 150f)
        {
            IsPersistent = true,
            FuelLevel = 0,
        };

        List<string> airports =
        [
            "AMSTERDAM, NL",
            "MUNICH, DE",
            "PARIS, FR",
            "LONDON, UK",
            "MADRID, ES",
            "ROME, IT",
            "VIENNA, AT",
            "ZURICH, CH",
            "BRUSSELS, BE",
            "COPENHAGEN, DK"
        ];


        Game.DisplayNotification("mpaircraft", "rogue", "~r~Airplane~w~ Info:", "~b~Flight KLM0601~w~:", $"~b~{airports.UseRandom()} ~w~-~b~LOS SANTOS, SA, US");
        Pilot1.WarpIntoVehicle(Plane, -1);
        Pilot2.WarpIntoVehicle(Plane, 0);


        Pilot1Blip = new Blip(Pilot1)
        {
            Color = Color.Purple,
            IsRouteEnabled = true,
        };

        return base.OnCalloutAccepted();
    }

    public override void Process()
    {
        if (!OnScene && Plane && Player.DistanceTo(Plane) < 30)
        {
            OnScene = true;
            Pilot1.Tasks.LeaveVehicle(Plane, LeaveVehicleFlags.LeaveDoorOpen);
            Game.DisplaySubtitle("Talk to the ~b~pilot");
        }
        if (!talk && Pilot1 && Player.DistanceTo(Pilot1) < 3)
        {
            Game.DisplayHelp("Press ~y~Y~w~ to talk to the ~p~Pilot");
            if (Game.IsKeyDown(Keys.Y) && GameFiber == null)
            {
                GameFiber = GameFiber.StartNew(() =>
                {
                    Suspect.Tasks.StandStill(34000);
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
                    SuspectBlip = new Blip(Suspect)
                    {
                        Color = Color.Orange,
                        IsRouteEnabled = false
                    };
                    talk = true;
                });
            }
        }
        if (!talk2 && Player.DistanceTo(Suspect) < 3)
        {
            Game.DisplayHelp($"Press ~y~Y~w~ to talk to ~o~{Functions.GetPersonaForPed(Suspect).FullName}.");

            if (Game.IsKeyDown(Keys.Y) && GameFiber2 == null)
            {
                GameFiber2 = GameFiber.StartNew(() =>
                {
                    Suspect.Tasks.StandStill(20000);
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
                    talk2 = true;
                    Game.DisplayHelp("Handle the situation. Press ~b~End~w~ to end the callout.");
                });
            }
        }


        this.OnEndPressed();

        base.Process();
    }

    public override void End()
    {
        Suspect.DismissIfExists();
        Plane.DismissIfExists();
        Pilot1.DismissIfExists();
        Pilot2.DismissIfExists();
        Pilot1Blip.DeleteIfExists();
        SuspectBlip.DeleteIfExists();

        GameFiber.SafeAbort();
        GameFiber2.SafeAbort();

        base.End();
    }
}
