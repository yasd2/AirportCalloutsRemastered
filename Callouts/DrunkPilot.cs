using AirportCalloutsRemastered.Utils.Extentions;

namespace AirportCalloutsRemastered.Callouts;

[CalloutInfo("AP.DrunkPilot", CalloutProbability.Medium)]
public class DrunkPilot : BaseCallout
{
    bool 
        IsSpeechFinishedCrew, IsSpeechFinishedPilot;

    Ped 
        Pilot, Crew1, Crew2, Crew3;

    Vector4
        PilotPos = new Vector4(new Vector3(-1545f, -3198f, 14f), 300f),
        Crew1Pos = new Vector4(new Vector3(-1523f, -3202f, 15f), 207f),
        Crew2Pos = new Vector4(new Vector3(-1525f, -3204f, 15f), 247f),
        Crew3Pos = new Vector4(new Vector3(-1520f, -3205f, 15f), 73f);

    Blip 
        Crew1Blip, PilotBlip;

    GameFiber 
        GameFiber, GameFiber2;

    public override bool OnBeforeCalloutDisplayed()
    {
        CalloutPosition = PilotPos.ToVector3();
        CalloutMessage = "Possible Intoxicated Pilot";

        ShowCalloutAreaBlipBeforeAccepting(CalloutPosition, 30f);
        AddMinimumDistanceCheck(20f, CalloutPosition);

        Functions.PlayScannerAudio("WE_HAVE CRIME_SUSPICIOUS_PERSON IN_05 AREA_LOS_SANTOS_INTERNATIONAL_02");

        return base.OnBeforeCalloutDisplayed();
    }

    public override bool OnCalloutAccepted()
    {
        Functions.PlayScannerAudio("RESPOND_CODE_2");
        
        Game.DisplayNotification("We've got a 911 call by flight attendants about a possible intoxicated pilot.");
        Game.DisplaySubtitle("Talk to the flight attendants");

        B_Area = new Blip(CalloutPosition, 30f)
        {
            Color = Color.Yellow,
            Alpha = 0.6f,
            IsRouteEnabled = true
        };


        return base.OnCalloutAccepted();
    }

    public override void Process()
    {
        if (!IsSceneSpawned && Player.DistanceTo(CalloutPosition) <= 120f)
        {
            try
            {
                B_Area.DeleteIfExists();

                Pilot = new MCPed("s_m_m_pilot_01", PilotPos);
                Crew1 = new MCPed("s_f_y_airhostess_01", Crew1Pos);
                Crew2 = new MCPed("s_f_y_airhostess_01", Crew2Pos);
                Crew3 = new MCPed("s_f_y_airhostess_01", Crew3Pos);

                Crew1Blip = new Blip(Crew1)
                {
                    IsFriendly = true,
                    IsRouteEnabled = true
                };

                IsSceneSpawned = true;
            }
            catch (Exception ex)
            {
                Game.LogTrivial($"Error spawning entities: {ex}");
                End();
            }
        }

        if (IsSceneSpawned && !IsSpeechFinishedCrew && Player.DistanceTo(Crew1) < 8)
        {
            Game.DisplayHelp("Press ~y~Y~w~ to talk to the ~b~flight attendants");

            if (Game.IsKeyDown(Keys.Y) && GameFiber == null)
            {
                GameFiber = GameFiber.StartNew(() =>
                {
                    Crew1.Tasks.StandStill(30000);
                    Game.DisplaySubtitle("~b~You~w~: Hello there, did you call about the pilot? ~g~[1/4]", 4000);
                    GameFiber.Wait(4500);
                    Game.DisplaySubtitle("~p~Suspect~w~: Yes, we did. We are really concerned about him, please! ~g~[2/4]", 3500);
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle("~b~You~w~: I'll go check on him. ~g~[3/4]", 4000);
                    GameFiber.Wait(4500);
                    Game.DisplaySubtitle("~p~Suspect~w~: Thank you officer. ~g~[4/4]", 3500);
                    GameFiber.Wait(4000);
                    Crew1Blip.DeleteIfExists();
                    PilotBlip = new Blip(Pilot)
                    {
                        IsFriendly = false,
                        IsRouteEnabled = false
                    };
                    Game.DisplayHelp("Go talk to the ~r~Pilot~w~.");
                    IsSpeechFinishedCrew = true;
                });
            }
        }

        if (IsSpeechFinishedCrew && Player.DistanceTo(Pilot) < 8.0 && !IsSpeechFinishedPilot)
        {
            Game.DisplayHelp("Press ~y~Y~w~ to talk to the ~r~pilot");
            if (Game.IsKeyDown(Keys.Y) && GameFiber2 == null)
            {
                GameFiber2 = GameFiber.StartNew(() =>
                {
                    Pilot.Tasks.Clear();
                    Pilot.Tasks.StandStill(30000);
                    if (RandomNumberGenerator1.Next(2)==1) Game.DisplayNotification("commonmenu", "mp_alerttriangle", "Odor of ~r~Alcohol", "", "You smell alcohol");
                    if (RandomNumberGenerator1.Next(2) == 1) Game.DisplayNotification("commonmenu", "mp_specitem_weed", "Sign of ~r~Cannabis", "", "The suspect has red eyes");
                    if (RandomNumberGenerator1.Next(2) == 1) Game.DisplayNotification("commonmenu", "mp_specitem_coke", "Sign of ~r~Cocaine", "", "The suspect has dilated pupils");
                    Game.DisplaySubtitle("~b~You:~w~ Sir, have you drunk any alcohol recently? ~g~[1/4]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle("~o~Pilot:~w~ D- Do you s- seriously think that I a- am drunk? ~g~[2/4]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle("~b~You:~w~ Do you give permission to a breathalyzer and drugalyzer test? ~g~[3/4]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle("~o~Pilot:~w~ S- Sure thing! ~g~[4/4]");
                    GameFiber.Wait(4000);
                    Game.DisplaySubtitle("~w~Test the ~r~pilot~w~ for ~r~alcohol ~w~and ~r~narcotics ~w~.");
                    GameFiber.Wait(4000);  
                    Game.DisplayHelp("Press ~b~End~w~ to end the callout.");
                    IsSpeechFinishedPilot = true;
                });
            }
        }

        if (Game.IsKeyDown(Keys.End)) End();
            

        base.Process();
    }

    public override void End()
    {
        Game.DisplayNotification("~g~We're Code 4.");

        Crew1Blip.DeleteIfExists();
        PilotBlip.DeleteIfExists();
        Pilot.DismissIfExists();
        Crew1.DismissIfExists();
        Crew2.DismissIfExists();
        Crew3.DismissIfExists();

        GameFiber.SafeAbort();
        GameFiber2.SafeAbort();

        base.End();
    }
}
