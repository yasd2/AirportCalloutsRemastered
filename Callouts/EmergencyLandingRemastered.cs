using LSPD_First_Response.Engine.Scripting.Entities;
using System;
using static Rage.Native.NativeFunction;

namespace AirportCalloutsRemastered.Callouts;

[CalloutInfo("AP.EmergencyLandingRemastered", CalloutProbability.Medium)]
public class EmergencyLandingRemastered : BaseCallout
{
    enum 
        VEHICLE_MISSION
    {
        MISSION_NONE = 0,               // 0
        MISSION_CRUISE,                 // 1
        MISSION_RAM,                    // 2
        MISSION_BLOCK,                  // 3
        MISSION_GOTO,                   // 4
        MISSION_STOP,                   // 5
        MISSION_ATTACK,                 // 6
        MISSION_FOLLOW,                 // 7
        MISSION_FLEE,                   // 8
        MISSION_CIRCLE,                 // 9
        MISSION_ESCORT_LEFT,            // 10
        MISSION_ESCORT_RIGHT,           // 11
        MISSION_ESCORT_REAR,            // 12
        MISSION_ESCORT_FRONT,           // 13
        MISSION_GOTO_RACING,            // 14
        MISSION_FOLLOW_RECORDING,       // 15
        MISSION_POLICE_BEHAVIOUR,       // 16
        MISSION_PARK_PERPENDICULAR,     // 17
        MISSION_PARK_PARALLEL,          // 18
        MISSION_LAND,                   // 19
        MISSION_LAND_AND_WAIT,          // 20
        MISSION_CRASH,                  // 21
        MISSION_PULL_OVER,               // 22
        MISSION_PROTECT                 // 23
    }

    Ped
        Pilot, Pilot2,
        Cop1, Cop2,
        Medic1, Medic2, Medic3, Medic4,
        Firefighter1, Firefighter2, Firefighter3, Firefighter4;

    Vehicle
        Plane,
        CopCar1, CopCar2,
        Ambulance1, Ambulance2,
        Firetruck1, Firetruck2;

    Blip
        B_Plane,
        B_CopCar1, B_CopCar2,
        B_Ambulance1, B_Ambulance2,
        B_Firetruck1, B_Firetruck2,

        B_Pilot;

    /// <summary>One position for reference vehicle, all others are spawned to the left of it</summary>
    Vector4
        V_Vehicle = new Vector4(new Vector3(1089.241f, 3043.792f, 39.14673f), 15.63066f),

        V_Plane_Spawn = new Vector4(new Vector3(298.8753f, 2864.448f, 99.823f), 290.8234f);
    Vector4 V_Plane_Runway_Start { get;} = new Vector4(new Vector3(1100.305f, 3087.771f, 39.09113f), 285.6299f);
        Vector4 V_Plane_Touchdown = new Vector4(new Vector3(1647.479f, 3235.157f, 39.13316f), 287.7706f);

    bool
        Lock1, Lock2, Lock3, Lock4,
        AreVehiclesDriving, HasPlaneLanded, PilotsAlive,
        IsLandingRunning;

    GameFiber
        GF_Dispatch, GF_AreVehiclesDriving, GF_Test;

    AutoDialogue AutoDialogue = new AutoDialogue();

    public override bool OnBeforeCalloutDisplayed()
    {
        CalloutPosition = V_Vehicle.ToVector3().Around2D(5f);
        ShowCalloutAreaBlipBeforeAccepting(CalloutPosition, 30f);
        //AddMinimumDistanceCheck(20f, CalloutPosition);
        CalloutMessage = "~b~~r~Emergency ~y~Landing~w~";

        //Functions.PlayScannerAudioUsingPosition("WE_HAVE AN EMERGENCY LANDING IN_OR_ON_POSITION", CalloutPosition);


        return base.OnBeforeCalloutDisplayed();
    }

    public override bool OnCalloutAccepted()
    {
        B_Area = new Blip(CalloutPosition)
        {
            Color = Color.Yellow,
            IsRouteEnabled = true,
        };

        GameFiber.StartNew(() =>
        {
            GameFiber.Wait(4000);

            if (AcceptanceState != CalloutAcceptanceState.Running) return;

            if (RandomNumberGenerator1.Next(2) == 1)
                Game.DisplayNotification("mpaircraft", "rogue", "ATC Notification", "~b~Message From LSIA CENTER~w~:", "Aircraft; '~b~NLS841'~w~ is on VFR approach for ~b~runway 15~w~.");
            else
                Game.DisplayNotification("mpaircraft", "rogue", "ATC Notification", "~b~Message From LSIA CENTER~w~:", "Aircraft; '~b~LSRGK30'~w~ is on VFR approach for ~b~runway 10~w~.");
        });

        return base.OnCalloutAccepted();
    }

    public override void Process()
    {
        if (!IsLandingRunning && Game.IsKeyDown(Keys.D1))
        {
            IsLandingRunning = true;
            GF_Test = Landing.StartLanding();
        }

        if (!Lock1 && Player.DistanceTo(CalloutPosition) < 200)
        {
            Game.DisplayNotification("mpaircraft", "rogue", "~r~Response~w~ Notification", "~b~Message From Airport Emergency Services Frequency~w~:", "~r~Engine 1~w~ on-scene.");
            Game.DisplayNotification("mpaircraft", "rogue", "~r~Response~w~ Notification", "~b~Message From Airport Emergency Services Frequency~w~:", "~r~Engine 2~w~ on-scene.");
            Lock1 = true;
        }
        if (!Lock2 && Player.DistanceTo(CalloutPosition) < 160)
        {
            Game.DisplayNotification("mpaircraft", "rogue", "~r~Response~w~ Notification", "~b~Message From Airport Emergency Services Frequency~w~:", "~b~Lincoln 2~w~ on-scene.");
            Lock2 = true;
        }
        if (!Lock3 && Player.DistanceTo(CalloutPosition) < 120)
        {
            Game.DisplayNotification("mpaircraft", "rogue", "~r~Response~w~ Notification", "~b~Message From Airport Emergency Services Frequency~w~:", "~r~Medic 8~w~ on-scene.");
            Game.DisplayNotification("mpaircraft", "rogue", "~r~Response~w~ Notification", "~b~Message From Airport Emergency Services Frequency~w~:", "~r~Medic 21~w~ on-scene.");
            Lock3 = true;
        }
        if (!Lock4 && Player.DistanceTo(CalloutPosition) < 80)
        {
            Game.DisplayNotification("mpaircraft", "rogue", "~r~Response~w~ Notification", "~b~Message From Airport Emergency Services Frequency~w~:", "~b~Adam 12~w~ on-scene.");
            Lock4 = true;
        }


        if (GF_Dispatch == null && Player.DistanceTo(CalloutPosition) < 60)
        {
            GF_Dispatch = GameFiber.StartNew(() =>
            {
                Game.DisplaySubtitle("~b~You~w~: Lincoln 18 on-scene.");
                GameFiber.Wait(3000);
                Game.DisplayNotification("mpaircraft", "rogue", "~r~Response~w~ Notification", "~b~Message From Airport Emergency Services Frequency~w~:", "~b~Lincoln 18~w~ on-scene.");
                GameFiber.Wait(3000);
                Game.DisplayNotification("mpaircraft", "rogue", "ATC Notification", "~b~Message From KLSA Tower~w~:", "Tower has reported that Aircraft '~b~NLS841'~w~ has ~b~2 souls~w~ on-board.");
                GameFiber.Wait(3000);
                Game.DisplaySubtitle("Wait for the ~b~Plane~w~ to land.");
                GameFiber.Wait(4500);
                B_Area.DeleteIfExists();

                Plane = new Vehicle("SHAMAL", V_Plane_Spawn.ToVector3(), V_Plane_Spawn.W)
                {
                    IsPersistent = true,
                    IsExplosionProof = true,
                    IsEngineOn = true,
                };
                Plane.Heading = V_Plane_Spawn.W;

                var speed = 50;
                Plane.Velocity = new Vector3
                (
                    Plane.ForwardVector.X * speed,
                    Plane.ForwardVector.Y * speed,
                    Plane.ForwardVector.Z * speed
                );


                //NativeFunction.Natives.CONTROL_LANDING_GEAR(Plane, 0);
                

                Pilot = new MCPed("s_m_m_pilot_01", Plane.Position, 0f);
                Pilot2 = new MCPed("s_m_m_pilot_01", Plane.Position, 0f);
                Pilot.WarpIntoVehicle(Plane, -1);
                Pilot2.WarpIntoVehicle(Plane, 0);
                NativeFunction.Natives.SET_DRIVER_ABILITY(Pilot, 1f);
                NativeFunction.Natives.SET_DRIVER_ABILITY(Pilot2, 1f);

                B_Plane = new Blip(Plane)
                { Color = Color.Purple };

                /*void TASK_​PLANE_​MISSION(
Ped pilot,
Vehicle aircraft,
Vehicle targetVehicle,
Ped targetPed,
float destinationX,
float destinationY,
float destinationZ,
int missionFlag,
float angularDrag,
float targetReached,
float targetHeading,
float maxZ,
float minZ,
BOOL precise
)*/
                Game.DisplaySubtitle("~r~TASK_​PLANE_​MISSION");
                NativeFunction.Natives.TASK_PLANE_MISSION(
                    Pilot,
                    Plane,
                    0,              // targetVehicle
                    0,              // targetPed
                    1100.30f,       // X
                    3087.77f,       // Y
                    300.0f,         // Z - VIEL HÖHER! (statt 49.09f)
                    (int)VEHICLE_MISSION.MISSION_CRUISE,
                    33f,            // speed
                    20f,            // TargetReachedDist
                    -1,             // heading
                    200.0f,         // FlightHeight - HÖHER! (statt 30f)
                    100.0f,         // MinHeightAboveTerrain - HÖHER! (statt 15f)
                    false
                );
                
                /*TASK_​PLANE_​MISSION(
                    Pilot, 
                    Plane, 
                    // targetVehicleIndex
                    0,
                    // targetPed
                    0,
                    // destination
                    1100.30f,
                    3087.77f,      // vplane runaway start + z: 10f
                    49.09f, 
                    // missionFlag
                    (int)VEHICLE_MISSION.MISSION_CRUISE, 
                    // speed m/s
                    33f,
                    // TargetReachedDist
                    20f, 
                    // Plane heading, -1 means egal
                    -1,
                    // FlightHeight
                    30,
                    // MinHeightAboveTerrain
                    15,
                    // bPrecise
                    false);*/

                GameFiber.WaitUntil(() => Plane && Plane.DistanceTo(V_Plane_Runway_Start.ToVector3()) <= 20f);


                Game.DisplaySubtitle("LandPlane");
                Pilot.Tasks.LandPlane(V_Plane_Runway_Start.ToVector3(), V_Plane_Touchdown.ToVector3());
            });
        }


        if (GF_AreVehiclesDriving == null && Plane && Plane.DistanceTo(V_Plane_Touchdown.ToVector3()) <= 15f)
        {
            GF_AreVehiclesDriving = GameFiber.StartNew(() =>
            {
                if (CopCar1 && Cop1)
                {
                    Cop1.Tasks.DriveToPosition(CopCar1, Plane.Position, 28, VehicleDrivingFlags.Emergency, 20f);
                    CopCar1.IsSirenSilent = false;
                }
                GameFiber.Wait(2000);

                if (CopCar2 && Cop2)
                {
                    Cop2.Tasks.DriveToPosition(CopCar2, Plane.Position, 28, VehicleDrivingFlags.Emergency, 20f);
                    CopCar2.IsSirenSilent = false;
                }
                GameFiber.Wait(2000);

                if (Ambulance1 && Medic1)
                {
                    Medic1.Tasks.DriveToPosition(Ambulance1, Plane.Position, 28, VehicleDrivingFlags.Emergency, 20f);
                    Ambulance1.IsSirenSilent = false;
                }
                GameFiber.Wait(2000);

                if (Ambulance2 && Medic3)
                {
                    Medic3.Tasks.DriveToPosition(Ambulance2, Plane.Position, 28, VehicleDrivingFlags.Emergency, 20f);
                    Ambulance2.IsSirenSilent = false;
                }
                GameFiber.Wait(2000);

                if (Firetruck1 && Firefighter1)
                {
                    Firefighter1.Tasks.DriveToPosition(Firetruck1, Plane.Position, 28, VehicleDrivingFlags.Emergency, 20f);
                    Firetruck1.IsSirenSilent = false;
                }
                GameFiber.Wait(2000);

                if (Firetruck2 && Firefighter3)
                {
                    Firefighter3.Tasks.DriveToPosition(Firetruck2, Plane.Position, 28, VehicleDrivingFlags.Emergency, 20f);
                    Firetruck2.IsSirenSilent = false;
                }
                GameFiber.Wait(2000);
            });
        }


        if (!HasPlaneLanded && Plane && Plane.Speed <= 2)
        {
            Plane.Velocity = Vector3.Zero;

            if (Pilot && Pilot2 && Pilot.IsAlive && Pilot2.IsAlive)
            {
                PilotsAlive = true;

                Pilot.Tasks.LeaveVehicle(LeaveVehicleFlags.LeaveDoorOpen);
                Pilot2.Tasks.LeaveVehicle(LeaveVehicleFlags.LeaveDoorOpen);
                Pilot2.Tasks.FollowNavigationMeshToPosition(Pilot.Position.Around2D(4f), Pilot.Heading, 2f);

                Game.DisplayNotification("mpaircraft", "rogue", "ATC Notification", "~b~Message From KLSA Tower~w~:", "Tower has reported that Aircraft '~b~NLS841'~w~ has ~b~landed ~g~successfully.");

                GameFiber.StartNew(() =>
                {
                    GameFiber.Wait(3000);
                    Game.DisplayNotification("~g~Now talk to the pilot with ~y~Y~s~.");

                    B_Pilot = new Blip(Pilot)
                    {
                        Color = Color.Green,
                    };
                });
            }
            else
            {
                Game.DisplayNotification("mpaircraft", "rogue", "ATC Notification", "~b~Message From KLSA Tower~w~:", "Tower has reported that Aircraft '~b~NLS841'~w~ has ~r~crashed!");

                GameFiber.StartNew(() =>
                {
                    GameFiber.Wait(3000);
                    Game.DisplayNotification("See what you can do. Render help, order the fire department and ~r~clear the scene!");
                });
            }

            HasPlaneLanded = true;
        }


        if (HasPlaneLanded && PilotsAlive)
        {
            if (!AutoDialogue.IsRegistered)
            {
                AutoDialogue.Register(new string[]
                {
                "~b~You:~w~ How are you, do you need any medical assistance?",
                "~y~Pilot:~w~ No I'm fine, ugh that was an awful landing.",
                "~b~You:~w~ You're lucky to be alive.",
                "~y~Pilot:~w~ Yeah, the airspeed indicator just went weird on us.",
                "~y~Pilot:~w~ We were in the clouds, it was probably the pitot tube.",
                "~y~Pilot:~w~ If it gets blocked the airspeed indicator can't measure the speed.",
                "~b~You:~w~ Okay, sir the medics will check you for any injury okay.",
                "~y~Pilot:~w~ Sure, thanks.",
                },
                () =>
                {
                    if (Pilot && Pilot2)
                    {
                        Pilot.Tasks.FollowNavigationMeshToPosition(Medic1.Position.Around2D(4f), Pilot.Heading, 2f, 4f, -1);
                        Pilot2.Tasks.FollowNavigationMeshToPosition(Medic3.Position.Around2D(4f), Pilot.Heading, 2f, 4f, -1);
                        B_Pilot.DeleteIfExists();
                    }
                });
            }

            if (Game.IsKeyDown(Keys.Y) && AutoDialogue.IsRegistered && !AutoDialogue.IsStarted && Player.DistanceTo(Pilot) <= 5f)
            {
                AutoDialogue.Start();
            }


        }



        if (!IsSceneSpawned && Player.DistanceTo(B_Area) <= 170f)
        {
            IsSceneSpawned = true;

            try
            {
                float offset = -5;

                CopCar1 = new Vehicle("police", V_Vehicle.ToVector3(), V_Vehicle.W);
                CopCar2 = new Vehicle("police2", CopCar1.GetOffsetPositionRight(offset));
                SetSirenSilent(CopCar1);
                SetSirenSilent(CopCar2);

                Ambulance1 = new Vehicle("ambulance", CopCar2.GetOffsetPositionRight(offset));
                Ambulance2 = new Vehicle("ambulance", Ambulance1.GetOffsetPositionRight(offset));
                SetSirenSilent(Ambulance1);
                SetSirenSilent(Ambulance2);

                Firetruck1 = new Vehicle("firetruk", Ambulance2.GetOffsetPositionRight(offset));
                Firetruck2 = new Vehicle("firetruk", Firetruck1.GetOffsetPositionRight(offset));
                SetSirenSilent(Firetruck1);
                SetSirenSilent(Firetruck2);



                Cop1 = new Cop(CopCar1.Position, 0f, Utils.Weapon.EWeapon.HeavyPistol);
                Cop2 = new Cop(CopCar2.Position, 0f, Utils.Weapon.EWeapon.HeavyPistol);

                Medic1 = new MCPed("s_m_m_paramedic_01", Ambulance1.Position, 0f);
                Medic2 = new MCPed("s_m_m_paramedic_01", Ambulance1.Position, 0f);

                Medic3 = new MCPed("s_m_m_paramedic_01", Ambulance2.Position, 0f);
                Medic4 = new MCPed("s_m_m_paramedic_01", Ambulance2.Position, 0f);

                Firefighter1 = new MCPed("s_m_y_fireman_01", Firetruck1.Position, 0f);
                Firefighter2 = new MCPed("s_m_y_fireman_01", Firetruck1.Position, 0f);

                Firefighter3 = new MCPed("s_m_y_fireman_01", Firetruck2.Position, 0f);
                Firefighter4 = new MCPed("s_m_y_fireman_01", Firetruck2.Position, 0f);

                Cop1.WarpIntoVehicle(CopCar1, -1);
                Cop2.WarpIntoVehicle(CopCar2, -1);

                Medic1.WarpIntoVehicle(Ambulance1, -1);
                Medic2.WarpIntoVehicle(Ambulance1, 0);

                Medic3.WarpIntoVehicle(Ambulance2, -1);
                Medic4.WarpIntoVehicle(Ambulance2, 0);

                Firefighter1.WarpIntoVehicle(Firetruck1, -1);
                Firefighter2.WarpIntoVehicle(Firetruck1, 0);

                Firefighter3.WarpIntoVehicle(Firetruck2, -1);
                Firefighter4.WarpIntoVehicle(Firetruck2, 0);

                NativeFunction.Natives.SET_DRIVER_ABILITY(Cop1, 1f);
                NativeFunction.Natives.SET_DRIVER_ABILITY(Cop2, 1f);
                NativeFunction.Natives.SET_DRIVER_ABILITY(Medic1, 1f);
                NativeFunction.Natives.SET_DRIVER_ABILITY(Medic3, 1f);
                NativeFunction.Natives.SET_DRIVER_ABILITY(Firefighter1, 1f);
                NativeFunction.Natives.SET_DRIVER_ABILITY(Firefighter3, 1f);

            }
            catch (Exception e)
            {
                Helper.Log("Failed to spawn the scene: " + e);
            }
        }


        this.OnEndPressed();

        base.Process();
    }

    public override void End()
    {
        Game.DisplayNotification("~g~We're Code 4.");

        GF_AreVehiclesDriving.SafeAbort();
        GF_Dispatch.SafeAbort();
        GF_Test.SafeAbort();

        Plane.DeleteIfExists();
        CopCar1.DeleteIfExists();
        CopCar2.DeleteIfExists();
        Ambulance1.DeleteIfExists();
        Ambulance2.DeleteIfExists();
        Firetruck1.DeleteIfExists();
        Firetruck2.DeleteIfExists();

        Pilot.DeleteIfExists();
        Pilot2.DeleteIfExists();
        Cop1.DeleteIfExists();
        Cop2.DeleteIfExists();
        Medic1.DeleteIfExists();
        Medic2.DeleteIfExists();
        Medic3.DeleteIfExists();
        Medic4.DeleteIfExists();
        Firefighter1.DeleteIfExists();
        Firefighter2.DeleteIfExists();
        Firefighter3.DeleteIfExists();
        Firefighter4.DeleteIfExists();

        B_CopCar1.DeleteIfExists();
        B_CopCar2.DeleteIfExists();
        B_Ambulance1.DeleteIfExists();
        B_Ambulance2.DeleteIfExists();
        B_Firetruck1.DeleteIfExists();
        B_Firetruck2.DeleteIfExists();

        B_Area.DeleteIfExists();

        B_Pilot.DeleteIfExists();

        B_Plane.DeleteIfExists();

        

        base.End();
    }

    public void SetSirenSilent(Vehicle vehicle)
    {
        if (!vehicle) return;
        vehicle.IsPersistent = true;
        vehicle.IsSirenOn = true;
        vehicle.IsSirenSilent = true;
    }
}






internal class Landing
{
    internal static GameFiber StartLanding() =>

        GameFiber.StartNew(() =>
        {
            Game.LogTrivial("Initialising landing");


            var annihilator = new Vehicle("alkonost", Game.LocalPlayer.Character.GetOffsetPositionUp(100f), 0f) { IsPersistent = true };
            var pilot = new Ped("s_m_m_pilot_02", Game.LocalPlayer.Character.GetOffsetPositionUp(100f), 0f) { IsPersistent = true };
            var swatPed1 = new Ped("s_m_y_swat_01", Game.LocalPlayer.Character.GetOffsetPositionUp(100f), 0f) { IsPersistent = true };
            var swatPed2 = new Ped("s_m_y_swat_01", Game.LocalPlayer.Character.GetOffsetPositionUp(100f), 0f) { IsPersistent = true };
            var swatPed3 = new Ped("s_m_y_swat_01", Game.LocalPlayer.Character.GetOffsetPositionUp(100f), 0f) { IsPersistent = true };







            pilot.WarpIntoVehicle(annihilator, -1);
            Game.LocalPlayer.Character.WarpIntoVehicle(annihilator, 2);
            swatPed1.WarpIntoVehicle(annihilator, 1);
            swatPed2.WarpIntoVehicle(annihilator, 3);
            swatPed3.WarpIntoVehicle(annihilator, 4);

            annihilator.IsEngineOn = true;
            Rage.Native.NativeFunction.Natives.SET_HELI_BLADES_FULL_SPEED(annihilator);
            GameFiber.Sleep(50);
            annihilator.Repair();
            annihilator.IsPositionFrozen = false;
            annihilator.Velocity = annihilator.ForwardVector * 200f;
            Vector3 runwayStart = new Vector3(-938.0177f, -3178.181f, 15.11256f);
            Vector3 runWayEnd = new Vector3(-1416.578f, -2902.475f, 15.11297f);
            Vector3 touchdown = runwayStart - 0.3f * (runwayStart - runWayEnd);
            Vector3 entry = runwayStart + 0.5f * (runwayStart - runWayEnd) + 40 * Vector3.WorldUp;

            Blip entryBlip = new Blip(entry) { NumberLabel = 1 };
            Blip touchdownBlip = new Blip(touchdown) { NumberLabel = 2 };
            Blip runwaystartblip = new Blip(runwayStart) { NumberLabel = 3 };
            Blip runwayendblip = new Blip(runWayEnd) { NumberLabel = 4 };
            Natives.TASK_PLANE_MISSION(pilot, annihilator, 0, 0, entry, 4, 100f, 63f, 75f, 50f);
            bool abort = false;
            while (annihilator.DistanceTo2D(entry) > 150f)
            {
                GameFiber.Yield();
                if (annihilator.Health == 0)
                {
                    abort = true;
                    break;
                }
                Game.DisplaySubtitle($"Distance to landing entry point: {annihilator.DistanceTo2D(entry)}");
                if (annihilator.HeightAboveGround < 40f) pilot.PlayAmbientSpeech("AIRCRAFT_WARNING_MALE_01", "ALTITUDE_WARNING_LOW", 0, SpeechModifier.ForceNormal);
            }
            Game.DisplayNotification("Starting to land phase 1");


            entry = runwayStart + 2f * (runwayStart - runWayEnd) + 20 * Vector3.WorldUp;
            Natives.TASK_PLANE_MISSION(pilot, annihilator, 0, 0, entry, 4, 80f, 63f, 60f, 30f);
            while (annihilator.DistanceTo2D(entry) > 80f)
            {
                GameFiber.Yield();
                Game.DisplaySubtitle($"Distance to landing entry point: {annihilator.DistanceTo2D(entry)}");
                if (annihilator.HeightAboveGround < 30f) pilot.PlayAmbientSpeech("AIRCRAFT_WARNING_MALE_01", "ALTITUDE_WARNING_LOW", 0, SpeechModifier.ForceNormal);
            }
            Game.DisplayNotification("Starting to land phase 2");

            entry = runwayStart + 1f * (runwayStart - runWayEnd) + 20 * Vector3.WorldUp;
            Natives.TASK_PLANE_MISSION(pilot, annihilator, 0, 0, entry, 4, 50f, 63f, 50f, 20f);
            while (annihilator.DistanceTo2D(entry) > 60f)
            {
                GameFiber.Yield();
                Game.DisplaySubtitle($"Distance to landing entry point: {annihilator.DistanceTo2D(entry)}");
                if (annihilator.HeightAboveGround < 20f) pilot.PlayAmbientSpeech("AIRCRAFT_WARNING_MALE_01", "ALTITUDE_WARNING_LOW", 0, SpeechModifier.ForceNormal);
            }
            Game.DisplayNotification("Starting to land phase final");
            Natives.TASK_PLANE_LAND(pilot, annihilator, runwayStart, runWayEnd);
            //if (!abort) pilot.Tasks.LandPlane(entry, touchdown).WaitForCompletion();
            if (entryBlip) entryBlip.Delete();

            while (!abort && annihilator.Speed > 0.5f)
            {
                GameFiber.Yield();
            }
            Game.DisplayNotification("Going to park");
            if (!abort) pilot.Tasks.DriveToPosition(new Vector3(-1345.543f, -2694.365f, 13.94494f), 7f, VehicleDrivingFlags.StopAtDestination);
        });
}




