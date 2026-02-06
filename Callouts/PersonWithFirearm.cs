using AirportCalloutsRemastered.Callouts;
using AirportCalloutsRemastered.Utils;
using LSPD_First_Response.Mod.API;
using LSPD_First_Response.Mod.Callouts;
using Rage;
using System.Collections.Generic;

namespace AirportCallouts.Callouts;

[CalloutInfo("AP.PersonWithFirearm", CalloutProbability.Medium)]
public class PersonWithFirearm : BaseCallout
{
    Ped Suspect;
    Blip BlipSuspect;
    Vector4 SpawnPoint;
    List<Vector4> SpawnPoints =
    [
        new Vector4(new Vector3(-940f, -2541f, 16f), 0f),
        new Vector4(new Vector3(-1102.464f, -2659.423f, 12.43623f), 356.0502f),
        new Vector4(new Vector3(-1019.983f, -2700.575f, 12.43467f), 250.0414f),
        new Vector4(new Vector3(-1050.367f, -2596.168f, 12.43633f), 150.5786f),
        new Vector4(new Vector3(-1003.294f, -2761.194f, 12.43541f), 150.9096f),
        new Vector4(new Vector3(-951.6248f, -2777.79f, 12.64419f), 148.8012f)
    ];

    enum EScenario
    {
        None,
        Flee,
        Fight,
    }
    EScenario Scenario;
    bool IsFight;

    public override bool OnBeforeCalloutDisplayed()
    {
        Helper.Log("We're in OnBeforeCalloutDisplayed");
        CalloutPosition = SpawnPoints.UseRandom().ToVector3();
        ShowCalloutAreaBlipBeforeAccepting(CalloutPosition, 30f);
        AddMinimumDistanceCheck(20f, CalloutPosition);
        CalloutMessage = "Person With A Firearm at LSIA";
        
        Functions.PlayScannerAudio("WE_HAVE CRIME_GUNFIRE_01 IN_05 AREA_LOS_SANTOS_INTERNATIONAL_02");

        Scenario = Scenario.UseRandom();
        Helper.Log($"Scenario = {Scenario}");

        return base.OnBeforeCalloutDisplayed();
    }

    public override bool OnCalloutAccepted()
    {
        Helper.Log("We're in OnCalloutAccepted");

        Functions.PlayScannerAudio("RESPOND_CODE_3 ");
        Suspect = new Ped(SpawnPoint.ToVector3(), SpawnPoint.W)
        {
            IsPersistent = true,
            BlockPermanentEvents = true,
        };

        List<WeaponHash> models = [WeaponHash.CarbineRifle, WeaponHash.Pistol50, WeaponHash.CombatPistol, WeaponHash.AssaultRifle];

        Suspect.Inventory.GiveNewWeapon(models.UseRandom(), 100, true);

        Game.DisplaySubtitle("Stop the suspect at any cost!");




        BlipSuspect = new Blip(Suspect);
        BlipSuspect.IsFriendly = false;
        BlipSuspect.IsRouteEnabled = true;

        return base.OnCalloutAccepted();
    }

    public override void Process()
    {
        if (!IsSceneSpawned) { Helper.Log("We're in Process"); IsSceneSpawned = true; }

        switch (Scenario)
        {
            case EScenario.None:
                if (Suspect && !IsFight) { Suspect.Tasks.Wander(); IsFight = true; }
                break;

            case EScenario.Flee:
                if (Suspect && Player.DistanceTo2D(Suspect) <= 20f && Pursuit == null)
                {
                    Pursuit = Functions.CreatePursuit();
                    Functions.AddPedToPursuit(Pursuit, Suspect);
                    Functions.SetPursuitIsActiveForPlayer(Pursuit, true);
                    Game.DisplaySubtitle("The suspect is fleeing!");
                }
                break;

            case EScenario.Fight:
                if (Suspect && Player.DistanceTo2D(Suspect) <= 20f && !IsFight)
                {
                    IsFight = true;
                    Suspect.RelationshipGroup = this.BadRelationship;
                    Suspect.Tasks.FightAgainstClosestHatedTarget(200f);

                    Game.DisplaySubtitle("Shots fired!");
                }
                break;
        }


        if (Suspect && (Suspect.IsDead || Suspect.IsCuffed)) 
            this.End();


        base.Process();
    }

    public override void End()
    {
        Helper.Log("We're in End");

        Suspect.DismissIfExists();
        BlipSuspect.DeleteIfExists();

        base.End();
    }
}
