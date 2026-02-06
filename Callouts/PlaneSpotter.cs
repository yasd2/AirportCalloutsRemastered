using AirportCalloutsRemastered.Callouts;
using AirportCalloutsRemastered.Utils;
using LSPD_First_Response.Mod.API;
using LSPD_First_Response.Mod.Callouts;
using Rage;
using Rage.Native;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AirportCallouts.Callouts;

[CalloutInfo("AP.PlaneSpotter", CalloutProbability.Medium)]
public class PlaneSpotter : BaseCallout
{
    Ped Suspect;
    Vector4 SuspectPos;
    List<Vector4> SuspectPositions =
    [
        new Vector4(new Vector3(-833.1934f, -2976.176f, 12.93933f), 152.9129f),
        new Vector4(new Vector3(-1084.084f, -3539.777f, 12.95568f), 330.6345f),
        new Vector4(new Vector3(-1855.157f, -3213.2f, 12.93931f), 320.5044f),
        new Vector4(new Vector3(-1886.297f, -2884.503f, 12.93925f), 245.7579f),
        new Vector4(new Vector3(-827f, -3394f, 15f), 50f),
    ];
    Blip SuspectBlip;
    bool PursuitCreated;
    enum EScenario
    {
        Flee,
        Friendly1,
        Firendly2
    }
    EScenario Scenario;
    bool ShowHelp, talk;
    GameFiber GameFiber;

    public override bool OnBeforeCalloutDisplayed()
    {
        this.SuspectPos = SuspectPositions.UseRandom();
        CalloutPosition = SuspectPos.ToVector3();

        this.ShowCalloutAreaBlipBeforeAccepting(CalloutPosition, 30f);
        this.AddMinimumDistanceCheck(20f, CalloutPosition);
        this.CalloutMessage = "Dangerous Plane Spotter";

        Functions.PlayScannerAudio("WE_HAVE CRIME_SUSPICIOUS_PERSON IN_05 AREA_LOS_SANTOS_INTERNATIONAL_02");

        Scenario = Scenario.UseRandom();
        Helper.Log($"Scenario = {Scenario}");

        return base.OnBeforeCalloutDisplayed();
    }

    public override bool OnCalloutAccepted()
    {
        Functions.PlayScannerAudio("RESPOND_CODE_2");
        Suspect = new Ped(SuspectPos.ToVector3(), SuspectPos.W)
        {
            IsPersistent = true,
            BlockPermanentEvents = true,
        };

        Game.DisplayNotification("We have got a call from LSIA ATC that a plane spotter is dangerously close to the airport.");

        SuspectBlip = new Blip(Suspect)
        {
            IsFriendly = true,
            IsRouteEnabled = true,
        };

        NativeFunction.Natives.TASK_START_SCENARIO_IN_PLACE(Suspect, "WORLD_HUMAN_PAPARAZZI", -1, true);

        return base.OnCalloutAccepted();
    }

    public override void Process()
    {
        if (Scenario is EScenario.Flee && !PursuitCreated && Player.DistanceTo(Suspect) < 30)
        {
            Suspect.Tasks.ClearImmediately();
            Pursuit = Functions.CreatePursuit();
            Functions.AddPedToPursuit(Pursuit, Suspect);
            Functions.SetPursuitIsActiveForPlayer(Pursuit, true);
            PursuitCreated = true;
            Functions.PlayScannerAudio("UNITS_RESPOND_CODE_99");
        }



        if (Scenario is EScenario.Friendly1 or EScenario.Firendly2 && !this.talk && Player.DistanceTo(Suspect) < 3)
        {
            if (!ShowHelp) { Game.DisplayHelp("Press ~y~Y~w~ to talk"); ShowHelp = true; }
            if (Game.IsKeyDown(Keys.Y) && GameFiber == null)
            {
                GameFiber = GameFiber.StartNew(() =>
                {
                    //this.Suspect.Tasks.Clear();
                    //this.Suspect.Tasks.StandStill(30000);

                    switch (RandomNumberGenerator1.Next(3))
                    {
                        case 0:
                            // Scenario 0: Friendly plane spotter
                            Game.DisplaySubtitle("~b~You:~w~ What'ya doing out here today? ~g~[1/8]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~o~Suspect:~w~ Just watching some planes. ~g~[2/8]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~b~You:~w~ You like watching planes? ~g~[3/8]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~b~You:~w~ There aint nothing wrong with that. ~g~[4/8]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~b~You:~w~ Just because of 9/11 we do have some higher security risks and all that. ~g~[5/8]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~b~You:~w~ When we have people standing too close to the tarmac and all that. ~g~[6/8]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~b~You:~w~ Just making sure everything's allright. ~g~[7/8]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~o~Suspect:~w~ Okay! ~g~[8/8]");
                            GameFiber.Wait(4000);
                            break;


                        case 1:
                            // Scenario 1: Nervous/suspicious plane spotter
                            Game.DisplaySubtitle("~b~You:~w~ Hey there, what brings you out here? ~g~[1/10]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~o~Suspect:~w~ Uh... just, you know, looking at planes. ~g~[2/10]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~b~You:~w~ You seem a bit nervous. Everything okay? ~g~[3/10]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~o~Suspect:~w~ Yeah, yeah! I'm fine. I'm a photographer, I take pictures of aircraft. ~g~[4/10]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~b~You:~w~ Mind if I see some ID? This is a restricted area. ~g~[5/10]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~o~Suspect:~w~ Oh, I didn't know. Here's my license. ~g~[6/10]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~b~You:~w~ Alright, looks good. You're gonna need to move along though. ~g~[7/10]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~b~You:~w~ Airport security's pretty tight these days. Can't have people this close to the runway. ~g~[8/10]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~o~Suspect:~w~ I understand, officer. Sorry about that. ~g~[9/10]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~b~You:~w~ No problem. Have a good day and stay safe. ~g~[10/10]");
                            GameFiber.Wait(4000);
                            break;


                        case 2:
                            // Scenario 2: Aviation enthusiast with knowledge
                            Game.DisplaySubtitle("~b~You:~w~ Afternoon. Can I ask what you're doing here? ~g~[1/9]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~o~Suspect:~w~ Oh hey officer! I'm plane spotting. Been tracking a rare 747 coming in today. ~g~[2/9]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~b~You:~w~ Plane spotting, huh? You do this often? ~g~[3/9]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~o~Suspect:~w~ Yeah, every weekend! I log tail numbers and flight routes. It's my hobby. ~g~[4/9]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~b~You:~w~ That's pretty interesting. Got any credentials or permission to be here? ~g~[5/9]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~o~Suspect:~w~ Well, no official permit, but I stay behind the fence. I know the rules. ~g~[6/9]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~b~You:~w~ Fair enough. Just be careful. Airport police don't always appreciate spectators. ~g~[7/9]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~o~Suspect:~w~ Absolutely, officer. I keep my distance and respect the boundaries. ~g~[8/9]");
                            GameFiber.Wait(4000);
                            Game.DisplaySubtitle("~b~You:~w~ Alright then. Enjoy your spotting, but if security asks you to leave, don't argue. ~g~[9/9]");
                            GameFiber.Wait(4000);
                            break;
                    }

                    Game.DisplayNotification("Handle the situation as you see fitting. Press ~b~END~w~ to end the callout");
                    this.talk = true;
                });
            }
        }


        if (Suspect && (Suspect.IsCuffed || Suspect.IsDead)) this.End();


        this.OnEndPressed();


        base.Process();
    }

    public override void End()
    {
        Game.DisplayNotification("~g~We're Code 4.");

        SuspectBlip.DeleteIfExists();
        Suspect.DismissIfExists();

        base.End();
    }
}
