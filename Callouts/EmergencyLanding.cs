using AirportCalloutsRemastered.Utils;
using LSPD_First_Response.Mod.API;
using LSPD_First_Response.Mod.Callouts;
using Rage;
using System.Drawing;
using System.Windows.Forms;

namespace AirportCallouts.Callouts;

[CalloutInfo("AP.EmergencyLanding", CalloutProbability.Medium)]
public class EmergencyLanding : Callout
{
    static Ped Player => Game.LocalPlayer.Character;
    Ped Suspect1, Suspect2;
    Vehicle police1, police2;
    Vehicle ems1, ems2;
    Vehicle firetruck1, firetruck2;
    Vehicle plane2;
    Ped firefighter1_1, firefighter1_2, firefighter2_1, firefighter2_2;
    Ped policeman_1, policeman_2;
    Ped medic1_1, medic1_2, medic2_1, medic2_2;
    Blip Suspect1Blip, Suspect2Blip;
    Blip PlaneBlip, Plane2Blip;
    Blip ems1blip, ems2blip;
    Blip firetruck1blip, firetruck2blip;
    Blip PilotBlip;
    Vector3 police1loc, police2loc;
    Vector3 ems1loc, ems2loc;
    Vector3 firetruck1loc, firetruck2loc;
    Vector3 PassengerGenPos;
    Vector3 response, response1;
    Vehicle Plane;
    Vector3 Eventually;
    Vector3 LandingStartPos;
    Vector3 LandingPos;
    Vector3 PlayerPosition, PlayerPositionSandy;
    Blip PlayerPositionBlip;
    bool init, insandy;
    GameFiber GameFiber;

    public override bool OnBeforeCalloutDisplayed()
    {
        LandingStartPos = new Vector3(532f, 2925f, 400f);
        LandingPos = new Vector3(1258f, 3133f, 50f);
        PassengerGenPos = new Vector3(-1553f, -3188f, 19f);
        Eventually = new Vector3(1781f, 3290f, 41f);
        response = new Vector3(-859f, -1636f, 3f);
        response1 = new Vector3(-841f, -1619f, 2f);
        PlayerPosition = new Vector3(-1327f, -2339f, 14f);
        PlayerPositionSandy = new Vector3(1083f, 3056f, 40f);
        if (Player.DistanceTo(this.PlayerPosition) <= Player.DistanceTo(this.PlayerPositionSandy))
        {
            PlayerPosition = new Vector3(-1327f, -2339f, 14f);
            insandy = false;
            police1loc = new Vector3(-1338f, -2362f, 14f);
            police2loc = new Vector3(-1334f, -2365f, 14f);
            ems1loc = new Vector3(-1318f, -2346f, 14f);
            ems2loc = new Vector3(-1315f, -2341f, 14f);
            firetruck1loc = new Vector3(-1321f, -2351f, 14f);
            firetruck2loc = new Vector3(-1324f, -2356f, 14f);
        }
        else if (Player.DistanceTo(this.PlayerPosition) >= Player.DistanceTo(this.PlayerPositionSandy))
        {
            PlayerPosition = new Vector3(1083f, 3056f, 40f);
            insandy = true;
            police1loc = new Vector3(1088f, 3047f, 40f);
            police2loc = new Vector3(1085f, 3046f, 40f);
            ems1loc = new Vector3(1082f, 3045f, 40f);
            ems2loc = new Vector3(1079f, 3044f, 40f);
            firetruck1loc = new Vector3(1076f, 3043f, 40f);
            firetruck2loc = new Vector3(1073f, 3042f, 40f);
        }

            ShowCalloutAreaBlipBeforeAccepting(PlayerPosition, 30f);
            CalloutMessage = "~b~~r~Emergency ~y~Landing~w~";
            CalloutPosition = PlayerPosition;
            Functions.PlayScannerAudioUsingPosition("WE_HAVE AN_01 EMERGENCY LANDING IN_05", PlayerPosition);
        
       
        return base.OnBeforeCalloutDisplayed();
    }

    public override bool OnCalloutAccepted()
    {
        Functions.PlayScannerAudio("RESPOND_CODE_3");
        if (!this.insandy)
        {
            this.police1 = new Vehicle("POLICE", this.police1loc, 20f);
            this.police2 = new Vehicle("POLICE2", this.police2loc, 20f);
            this.ems1 = new Vehicle("AMBULANCE", this.ems1loc, 20f);
            this.ems2 = new Vehicle("AMBULANCE", this.ems2loc, 20f);
            this.firetruck1 = new Vehicle("FIRETRUK", this.firetruck1loc, 20f);
            this.firetruck2 = new Vehicle("FIRETRUK", this.firetruck2loc, 20f);
        }
        else
        {
            this.police1 = new Vehicle("POLICE", this.police1loc, 20f);
            this.police2 = new Vehicle("POLICE2", this.police2loc, 20f);
            this.ems1 = new Vehicle("AMBULANCE", this.ems1loc, 20f);
            this.ems2 = new Vehicle("AMBULANCE", this.ems2loc, 20f);
            this.firetruck1 = new Vehicle("FIRETRUK", this.firetruck1loc, 20f);
            this.firetruck2 = new Vehicle("FIRETRUK", this.firetruck2loc, 20f);
        }
      police1.IsPersistent = true;
        police2.IsPersistent = true;
        ems1.IsPersistent = true;
        ems2.IsPersistent = true;
        firetruck1.IsPersistent = true;
        firetruck2.IsPersistent = true;
        this.medic1_1 = new Ped("s_m_m_paramedic_01", this.ems1loc, 0.0f);
        this.medic1_1.WarpIntoVehicle(this.ems1, -1);
        this.medic1_2 = new Ped("s_m_m_paramedic_01", this.ems1loc, 0.0f);
        this.medic1_2.WarpIntoVehicle(this.ems1, 0);
        this.medic2_1 = new Ped("s_m_m_paramedic_01", this.ems2loc, 0.0f);
        this.medic2_1.WarpIntoVehicle(this.ems2, -1);
        this.medic2_2 = new Ped("s_m_m_paramedic_01", this.ems2loc, 0.0f);
        this.medic2_2.WarpIntoVehicle(this.ems2, 0);
        this.firefighter1_1 = new Ped("s_m_y_fireman_01", this.firetruck1loc, 0.0f);
        this.firefighter1_1.WarpIntoVehicle(this.firetruck1, -1);
        this.firefighter1_2 = new Ped("s_m_y_fireman_01", this.firetruck1loc, 0.0f);
        this.firefighter1_2.WarpIntoVehicle(this.firetruck1, 0);
        this.firefighter2_1 = new Ped("s_m_y_fireman_01", this.firetruck2loc, 0.0f);
        this.firefighter2_1.WarpIntoVehicle(this.firetruck2, -1);
        this.firefighter2_2 = new Ped("s_m_y_fireman_01", this.firetruck2loc, 0.0f);
        this.firefighter2_2.WarpIntoVehicle(this.firetruck2, 0);
        this.policeman_1 = new Ped("s_m_y_cop_01", this.police1loc, 0.0f);
        this.policeman_1.WarpIntoVehicle(this.police1, -1);
        this.policeman_2 = new Ped("s_f_y_cop_01", this.police2loc, 0.0f);
        this.policeman_2.WarpIntoVehicle(this.police2, -1);

        this.PlayerPositionBlip = new Blip(this.PlayerPosition);
        this.PlayerPositionBlip.IsRouteEnabled = true;
        this.police1.IsSirenOn = true;
        this.police1.IsSirenSilent = true;
        this.police2.IsSirenOn = true;
        this.police2.IsSirenSilent = true;
        this.ems1.IsSirenOn = true;
        this.ems1.IsSirenSilent = true;
        this.ems2.IsSirenOn = true;
        this.ems2.IsSirenSilent = true;
        this.firetruck1.IsSirenOn = true;
        this.firetruck1.IsSirenSilent = true;
        this.firetruck2.IsSirenOn = true;
        this.firetruck2.IsSirenSilent = true;
        if (!this.insandy)
        {
            Game.DisplayNotification("mpaircraft", "rogue", "ATC Notification", "~b~Message From LSIA CENTER~w~:", "Aircraft; '~b~NLS841'~w~ is on VFR approach for ~b~runway 15~w~.");
        }
        else
        {
            Game.DisplayNotification("mpaircraft", "rogue", "ATC Notification", "~b~Message From LSIA CENTER~w~:", "Aircraft; '~b~LSRGK30'~w~ is on VFR approach for ~b~runway 10~w~.");
        }
        if (Player.DistanceTo(this.PlayerPosition) < 200)
        {
            Functions.PlayScannerAudio("INSERT_04");
            Game.DisplayNotification("mpaircraft", "rogue", "~r~Response~w~ Notification", "~b~Message From Airport Emergency Services Frequency~w~:", "~r~Engine 1~w~ on-scene.");
            Functions.PlayScannerAudio("OUTRO_03");
            Functions.PlayScannerAudio("INSERT_04");
            Game.DisplayNotification("mpaircraft", "rogue", "~r~Response~w~ Notification", "~b~Message From Airport Emergency Services Frequency~w~:", "~r~Engine 2~w~ on-scene.");
            Functions.PlayScannerAudio("OUTRO_03");
        }
        if (Player.DistanceTo(this.PlayerPosition) < 180)
        {
            Functions.PlayScannerAudio("INSERT_04");
            Game.DisplayNotification("mpaircraft", "rogue", "~r~Response~w~ Notification", "~b~Message From Airport Emergency Services Frequency~w~:", "~b~Lincoln 2~w~ on-scene.");
            Functions.PlayScannerAudio("OUTRO_03");
        }
        if (Player.DistanceTo(this.PlayerPosition) < 100)
        {
            Functions.PlayScannerAudio("INSERT_04");
            Game.DisplayNotification("mpaircraft", "rogue", "~r~Response~w~ Notification", "~b~Message From Airport Emergency Services Frequency~w~:", "~r~Medic 8~w~ on-scene.");
            Functions.PlayScannerAudio("OUTRO_03");
            Functions.PlayScannerAudio("INSERT_04");
            Game.DisplayNotification("mpaircraft", "rogue", "~r~Response~w~ Notification", "~b~Message From Airport Emergency Services Frequency~w~:", "~r~Medic 21~w~ on-scene.");
            Functions.PlayScannerAudio("OUTRO_03");
        }
        if (Player.DistanceTo(this.PlayerPosition) < 90)
        {
            Functions.PlayScannerAudio("INSERT_04");
            Game.DisplayNotification("mpaircraft", "rogue", "~r~Response~w~ Notification", "~b~Message From Airport Emergency Services Frequency~w~:", "~b~Adam 12~w~ on-scene.");
            Functions.PlayScannerAudio("OUTRO_03");
        }
        return base.OnCalloutAccepted();
    }

    public override void Process()
    {
        base.Process();
        if (Player.DistanceTo(this.PlayerPosition) >= 60.0 || this.init)
            return;
        Game.LogTrivial("-5");
        Game.DisplaySubtitle("~b~You~w~: Lincoln 18 on-scene.");
        Game.LogTrivial("-4");
        Functions.PlayScannerAudio("INSERT_04");
        Game.LogTrivial("-3");
        Game.DisplayNotification("mpaircraft", "rogue", "~r~Response~w~ Notification", "~b~Message From Airport Emergency Services Frequency~w~:", "~b~Lincoln 18~w~ on-scene.");
        Game.LogTrivial("-2");
        this.init = true;
        Game.LogTrivial("-1");
        Game.DisplayNotification("mpaircraft", "rogue", "ATC Notification", "~b~Message From KLSA Tower~w~:", "Tower has reported that Aircraft '~b~NLS841'~w~ has ~b~2 souls~w~ on-board.");
        Game.LogTrivial("0");
        Game.DisplaySubtitle("Wait for the ~b~Plane~w~ to land.");
        Game.LogTrivial("1");
        if (GameFiber == null)
        {
            GameFiber = GameFiber.StartNew(() =>
            {
                GameFiber.Wait(4500);
                PlayerPositionBlip.DeleteIfExists();
                Game.LogTrivial("2-7");
                this.Response();
            });
        }
    }

    private void Response()
    {
        Game.LogTrivial("Response");
        Game.LogTrivial("Spawning pilot1 & 2");
        this.Suspect2 = new Ped("s_m_m_pilot_01", this.PassengerGenPos, 150f);
        this.Suspect1 = new Ped("s_m_m_pilot_01", this.PassengerGenPos, 150f);
        if (this.insandy)
        {
            this.plane2 = new Vehicle("SHAMAL", this.LandingStartPos, 280f);
            Game.LogTrivial("INSANDY: 1");
            this.Plane2Blip = new Blip((Entity)this.plane2);
            Game.LogTrivial("INSANDY: 2");
            this.Suspect1.BlockPermanentEvents = true;
            Game.LogTrivial("INSANDY: 3");
            this.Suspect1.WarpIntoVehicle(this.plane2, -1);
            this.Suspect2.WarpIntoVehicle(this.plane2, 0);
            ((Entity)this.Suspect1).IsPersistent = true;
            this.Suspect2.BlockPermanentEvents = true;
            ((Entity)this.Suspect2).IsPersistent = true;
            Game.LogTrivial("INSANDY: 4");
            this.plane2.FuelLevel = 0.0f;
            this.Suspect1.Tasks.LandPlane(this.plane2, this.LandingStartPos, this.LandingPos);
            Game.LogTrivial("INSANDY: 5");
            GameFiber.Wait(5000);
            Game.LogTrivial("INSANDY: 6");
            GameFiber.Wait(25000);
            ((Entity)this.plane2).IsExplosionProof = true;
            Game.LogTrivial("INSANDY: 7");
            Game.LogTrivial("INSANDY: 8");


            Vector3 position = plane2.Position;


            Vector3 vector3_1 = position.Around2D(20f);
            policeman_1.Tasks.DriveToPosition(vector3_1, 10f, VehicleDrivingFlags.Emergency);
            police1.IsSirenSilent = false;
            GameFiber.Wait(2000);

            Suspect1.Tasks.LeaveVehicle(plane2, LeaveVehicleFlags.LeaveDoorOpen);
            Game.DisplayHelp("Check in with the the ~r~plane");

            Vector3 vector3_2 = position.Around2D(20f);
            policeman_2.Tasks.DriveToPosition(vector3_2, 10f, VehicleDrivingFlags.Emergency);
            police2.IsSirenSilent = false;
            GameFiber.Wait(2000);

            Vector3 vector3_3 = position.Around2D(20f);
            firefighter2_1.Tasks.DriveToPosition(vector3_3, 10f, VehicleDrivingFlags.Emergency);
            firetruck2.IsSirenSilent = false;
            GameFiber.Wait(2000);

            Vector3 vector3_4 = position.Around2D(20f);
            firefighter1_1.Tasks.DriveToPosition(vector3_4, 10f, VehicleDrivingFlags.Emergency);
            firetruck1.IsSirenSilent = false;
            GameFiber.Wait(2000);

            Vector3 vector3_5 = position.Around2D(20f);
            medic1_1.Tasks.DriveToPosition(vector3_5, 10f, VehicleDrivingFlags.Emergency);
            ems1.IsSirenSilent = false;

            position = Player.Position;
            Vector3 vector3_6 = position.Around2D(5f);
            Suspect1.Tasks.GoStraightToPosition(vector3_6, 5f, 0.0f, 0.0f, 0);
            GameFiber.Wait(2000);

            position = plane2.Position;
            Vector3 vector3_7 = position.Around2D(20f);
            medic2_1.Tasks.DriveToPosition(vector3_7, 10f, VehicleDrivingFlags.Emergency);
            ems2.IsSirenSilent = false;


            Conversation();
        }
        else
        {
            plane2 = new Vehicle("MILJET", response, 131f);
            Plane2Blip = new Blip(plane2);
            Game.DisplaySubtitle("Move in to the ~r~CRASHSITE");
            Game.LogTrivial("14");
            plane2.FuelLevel = 0.0f;
            Suspect1.BlockPermanentEvents = true;
            Suspect1.WarpIntoVehicle(plane2, -1);
            Suspect2.WarpIntoVehicle(plane2, 0);
            Suspect1.IsPersistent = true;
            Suspect2.BlockPermanentEvents = true;
            Suspect2.IsPersistent = true;
            Suspect1.Tasks.LandPlane(LandingStartPos, LandingPos);

            Vector3 vector3_1 = response1.Around2D(20f);
            policeman_1.Tasks.DriveToPosition(vector3_1, 30f, VehicleDrivingFlags.Emergency);
            police1.IsSirenSilent = false;
            GameFiber.Wait(2000);

            Game.DisplayHelp("Follow the ~r~First Responders~w~!");
            Vector3 vector3_2 = response1.Around2D(20f);
            policeman_2.Tasks.DriveToPosition(vector3_2, 30f, VehicleDrivingFlags.Emergency);
            police2.IsSirenSilent = false;
            GameFiber.Wait(2000);

            Vector3 vector3_3 = this.response1.Around2D(20f);
            firefighter2_1.Tasks.DriveToPosition(vector3_3, 30f, VehicleDrivingFlags.Emergency);
            firetruck2.IsSirenSilent = false;
            GameFiber.Wait(2000);

            Vector3 vector3_4 = response1.Around2D(20f);
            firefighter1_1.Tasks.DriveToPosition(vector3_4, 30f, VehicleDrivingFlags.Emergency);
            firetruck1.IsSirenSilent = false;
            GameFiber.Wait(2000);

            Vector3 vector3_5 = response1.Around2D(20f);
            medic1_1.Tasks.DriveToPosition(vector3_5, 30f, VehicleDrivingFlags.Emergency);
            ems1.IsSirenSilent = false;
            GameFiber.Wait(2000);

            Vector3 vector3_6 = response1.Around2D(20f);
            medic2_1.Tasks.DriveToPosition(vector3_6, 30f, VehicleDrivingFlags.Emergency);
            ems2.IsSirenSilent = false;

            Game.DisplayNotification("Press ~r~'End'~w~ when you're on scene, to end the callout");
        }
    }

    private void Conversation()
    {
        Game.DisplayHelp("Talk to the ~r~Pilot.");
        PilotBlip = new Blip(Suspect1);
        PilotBlip.Color = Color.Purple;
        do
        {
            GameFiber.Yield();
        }
        while ((double)((Entity)Game.LocalPlayer.Character).DistanceTo((ISpatial)this.Suspect1) >= 5.0);
        Game.DisplayHelp("Press ~b~'Y' ~w~to talk to the ~y~pilot.");
        do
        {
            GameFiber.Yield();
        }
        while (!Game.IsKeyDown(Keys.Y));
        Game.DisplaySubtitle("~b~You:~w~ How are you, do you need any medical assistance?");
        GameFiber.Wait(4000);
        Game.DisplaySubtitle("~y~Pilot:~w~ No I'm fine, uhg that was an awful landing.");
        GameFiber.Wait(4000);
        Game.DisplaySubtitle("~b~You:~w~ You're lucky to be alive.");
        GameFiber.Wait(4000);
        Game.DisplaySubtitle("~y~Pilot:~w~ Yeah, the airspeed indicator just went weird on us,");
        GameFiber.Wait(4000);
        Game.DisplaySubtitle("~y~Pilot:~w~ We were in the clouds, it was probaply the pitot tube.");
        GameFiber.Wait(4000);
        Game.DisplaySubtitle("~y~Pilot:~w~ If it gets blocked the airspeed indicator can't measure the speed.");
        GameFiber.Wait(4000);
        Game.DisplaySubtitle("~b~You:~w~ Okay, sir the medics will check you for any injury okay.");
        GameFiber.Wait(4000);
        Game.DisplaySubtitle("~y~Pilot:~w~ Sure, thanks.");
        GameFiber.Wait(2000);
        TaskInvoker tasks = Suspect1.Tasks;
        Vector3 position = medic1_2.Position;
        Vector3 vector3 = position.Around2D(5f);
        tasks.GoStraightToPosition(vector3, 5f, 0.0f, 0.0f, 0);
        this.Conversation2();
    }

    private void Conversation2()
    {
        Game.DisplayHelp("Call the ~y~'FAA'~w~ by pressing ~y~'T'");
        do
        {
            GameFiber.Yield();
        }
        while (!Game.IsKeyDown(Keys.T));
        Functions.PlayScannerAudio("CALL");
        int num = (int)Game.DisplayNotification("~b~Calling...");
        GameFiber.Wait(1000);
        Game.DisplayHelp("Welcome to ~y~Federal Aviation Administration. ~b~You're the 20th in line.");
        GameFiber.Wait(4000);
        Game.DisplayHelp("We won't make you sit through that so we'll just skip that part.");
        GameFiber.Wait(4000);
        Game.FadeScreenOut(2000, true);
        GameFiber.Wait(1000);
        Game.FadeScreenIn(2000, true);
        Game.DisplaySubtitle("~p~FAA:~w~ Hello, you've reached the Federal Aviation Administration, what can I do for you?");
        Functions.PlayScannerAudio("FAA_HELP_LINE_1_AIRCALL");
        GameFiber.Wait(5000);
        Game.DisplaySubtitle("~b~You:~w~ Hello, I'm an officer with the Blaine County Sherff Office, there has been a plane crash all two passengers are safe.");
        GameFiber.Wait(4000);
        Game.DisplaySubtitle("~b~You:~w~ The plane's registration numer is LS-RGK30");
        GameFiber.Wait(4000);
        Game.DisplaySubtitle("~p~FAA:~w~ Okay officer I'll send a crew out there to continue the investigation");
        Functions.PlayScannerAudio("FAA_INVEST_LINE_1_AIRCALL");
        GameFiber.Wait(4000);
        Game.DisplayHelp("The ~r~Plane~w~ will now be picked up.");
        GameFiber.Wait(2000);
        Game.FadeScreenOut(2000, true);
        plane2.DeleteIfExists();
        Game.FadeScreenIn(2000, true);
        GameFiber.Wait(4000);
        base.End();
    }

    public override void End()
    {
        GameFiber.SafeAbort();

        Suspect1.DismissIfExists();
        Suspect2.DismissIfExists();
        Plane.DismissIfExists();
        this.Suspect1Blip.DeleteIfExists();
        this.Suspect2Blip.DeleteIfExists();
        this.PlayerPositionBlip.DeleteIfExists();
        this.police1.DismissIfExists();
        this.plane2.DismissIfExists();
        this.police2.DismissIfExists();
        this.firetruck1.DismissIfExists();
        this.firetruck2.DismissIfExists();
        this.ems1.DismissIfExists();
        this.ems2.DismissIfExists();
        this.Plane2Blip.DeleteIfExists();
        this.PlaneBlip.DeleteIfExists();
        this.firetruck1blip.DeleteIfExists();
        this.firetruck2blip.DeleteIfExists();
        this.ems1blip.DeleteIfExists();
        this.ems2blip.DeleteIfExists();
        this.PilotBlip.DeleteIfExists();
        this.policeman_1.DeleteIfExists();
        this.policeman_2.DeleteIfExists();
        this.firefighter1_1.DeleteIfExists();
        this.firefighter1_2.DeleteIfExists();
        this.firefighter2_1.DeleteIfExists();
        this.firefighter2_2.DeleteIfExists();
        this.medic1_1.DeleteIfExists();
        this.medic1_2.DeleteIfExists();
        this.medic2_1.DeleteIfExists();
        this.medic2_2.DeleteIfExists();

        base.End();
    }
}
