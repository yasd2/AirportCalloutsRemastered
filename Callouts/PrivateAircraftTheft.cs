using AirportCalloutsRemastered.Callouts;
using AirportCalloutsRemastered.Utils;
using LSPD_First_Response.Mod.API;
using LSPD_First_Response.Mod.Callouts;
using Rage;
using System.Windows.Forms;

namespace AirportCallouts.Callouts;

[CalloutInfo("AP.PrivateAircraftTheft", CalloutProbability.Medium)]
public class PrivateAircraftTheft : BaseCallout
{
    Vehicle plane;
    Ped suspect;
    LHandle planepursuit;
    Blip Suspectblip;
    Vector3 slocation, slocation_ls = new Vector3(-995f, -2983f, 15f), slocation_sandy = new Vector3(1730f, 3315f, 41.8f);
    bool PursuitCreated, insandy_pat, CruiseWV, DispatchUpdate, DUD, CanAcceptCall, HasCallStarted;
    float StartDToSpawn, ThirdDToSpawn;
    GameFiber GameFiber;

    public override bool OnBeforeCalloutDisplayed()
    {
        if (Player.DistanceTo(slocation_ls) <= Player.DistanceTo(slocation_sandy))
        {
            this.slocation = new Vector3(1737f, 3289f, 41.8f);
            this.insandy_pat = true;
        }
        else
        {
            this.slocation = new Vector3(-995f, -2983f, 15f);
            this.insandy_pat = false;
        }


        this.StartDToSpawn = Player.DistanceTo(this.slocation);
        this.ThirdDToSpawn = this.StartDToSpawn / 3f;
        this.ShowCalloutAreaBlipBeforeAccepting(this.slocation, 30f);
        this.AddMinimumDistanceCheck(3f, this.slocation);


        this.CalloutMessage = "Private Aircraft Theft";
        this.CalloutPosition = this.slocation;


        Functions.PlayScannerAudio("ALL_UNITS UNITS_RESPOND_CODE_03");



        return base.OnBeforeCalloutDisplayed();
    }

    public override bool OnCalloutAccepted()
    {
        //Functions.PlayScannerAudio("RESPOND_CODE_3");

        if (this.insandy_pat)
            this.plane = new Vehicle("CUBAN800", this.slocation, 195f);
        else
            this.plane = new Vehicle("NIMBUS", this.slocation);

        plane.IsPersistent = true;

        this.suspect = this.plane.CreateRandomDriver();
        suspect.IsPersistent = true;
        this.suspect.BlockPermanentEvents = true;

        this.Suspectblip = suspect.AttachBlip();
        this.Suspectblip.IsRouteEnabled = true;

        return base.OnCalloutAccepted();
    }

    public override void Process()
    {
        base.Process();

        this.OnEndPressed();

        if (Player.DistanceTo(slocation) < ThirdDToSpawn && !DispatchUpdate)
        {
            //Functions.PlayScannerAudio("DISPATCH_INTRO_01");
            Game.DisplaySubtitle("~b~Dispatch:~w~ Attention all units, we have an update on the suspect. The suspect does not have a license.");
            this.DispatchUpdate = true;
            //Functions.PlayScannerAudio("ATTENTION_ALL_UNITS WE_HAVE AN UPDATE_AIRCALL ON_01 THE_AIRCALL 1_SUSPECTS A_01 THE_AIRCALL SUSPECT_AIRCALL DOES_AIRCALL NOT_AIRCALL HAVE_AIRCALL A_01 LICENSE_AIRCALL");
        }


        if (!this.CruiseWV && Player.DistanceTo(suspect) < 75f)
        {
            this.suspect.Tasks.CruiseWithVehicle(20f);
            this.CruiseWV = true;
        }


        if (!PursuitCreated && Player.DistanceTo(suspect) < 15f)
        {
            this.suspect.Tasks.CruiseWithVehicle(20f);
            this.planepursuit = Functions.CreatePursuit();
            Functions.AddPedToPursuit(this.planepursuit, this.suspect);
            Functions.SetPursuitIsActiveForPlayer(this.planepursuit, true);
            this.PursuitCreated = true;
        }

        if (this.PursuitCreated && !Functions.IsPursuitStillRunning(this.planepursuit))
        {
            Game.DisplayHelp("Press the ~o~0~w~ key to call the FAA and leave the call");
            Suspectblip.DeleteIfExists();
            CanAcceptCall = true;
        }

        if (Game.IsKeyDown(Keys.D0) && CanAcceptCall && !HasCallStarted)
        {
            HasCallStarted = true;
            Functions.PlayScannerAudio("CALL");
            Game.DisplayNotification("~b~Calling...");
            GameFiber = GameFiber.StartNew(() =>
            {
                GameFiber.Wait(4000);
                this.Process2();
            });
        }
    }

    private void Process2()
    {
        Functions.PlayScannerAudio("FAA_CANDO_LINE_2_AIRCALL");
        Game.DisplaySubtitle("~p~FAA:~w~ Hello, you've reached the Federal Aviation Administration, how can I help you?");
        //Functions.PlayScannerAudio("FAA_CANDO_LINE_2_AIRCALL_2");
        Game.LogTrivial("Played audio");
        GameFiber.Wait(4000);
        if (this.insandy_pat)
            Game.DisplaySubtitle("~b~You:~w~ Hello, I'm an officer with the Blaine County Sheriff Office, there has been a plane crash all two passengers are safe.");
        else if (!this.insandy_pat)
            Game.DisplaySubtitle("~b~You:~w~ Hello, I'm an officer with the LSPD, a plane was stolen, the plane has been stopped");
        GameFiber.Wait(4000);
        Game.DisplaySubtitle("~b~You:~w~ The plane...");

        Game.DisplayHelp("~b~Press ~o~'1'~b~ if the plane is okay, or press ~o~'2'~b~ if the plane has exploded.", true);
        do
        {
            GameFiber.Yield();
            
            if (Game.IsKeyDown(Keys.D1))
                goto label_5;
        }
        while (!Game.IsKeyDown(Keys.D2));
        goto label_7;
    label_5:
        Game.HideHelp();
        Game.DisplaySubtitle("~b~You:~w~ The plane's in a good condition, could you send a crew to take care of the plane");
        goto label_9;
    label_7:
        Game.HideHelp();
        Game.DisplaySubtitle("~b~You:~w~ The plane has exploded, could you send a crew to take care of the plane");
    label_9:
        GameFiber.Wait(4000);
        Game.DisplaySubtitle("~p~FAA:~w~ Okay officer I'll send a crew out there to continue the investigation.");
        Functions.PlayScannerAudio("FAA_INVEST_LINE_1_AIRCALL");
        Game.DisplayHelp("You can leave now. Press End to end the callout.");

    }

    public override void End()
    {
        Game.DisplayNotification("~g~We're Code 4.");

        suspect.DismissIfExists();
        plane.DismissIfExists();
        Suspectblip.DeleteIfExists();

        GameFiber.SafeAbort();

        base.End();
    }
}
