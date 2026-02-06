using AirportCalloutsRemastered.Callouts;
using AirportCalloutsRemastered.Utils;
using LSPD_First_Response.Mod.API;
using LSPD_First_Response.Mod.Callouts;
using Rage;
using System.Collections.Generic;
using System.Drawing;

namespace AirportCallouts.Callouts;

[CalloutInfo("AP.NudePersonInMetroStation", CalloutProbability.Medium)]
public class NudePersonInMetroStation : BaseCallout
{
    Ped Suspect;
    Vector4 SuspectPos;
    static List<Vector4> SuspectPositions = 
    [
        // Metro1 bei Police Station
        new Vector4(new Vector3(-904f, -2316f, -3f), 61f),
        new Vector4(new Vector3(-914.5178f, -2351.033f, -4.50752f), 75.15736f),
        new Vector4(new Vector3(-872.6811f, -2322.513f, -4.507766f), 68.35416f),
        new Vector4(new Vector3(-898.143f, -2349.543f, -12.73272f), 337.671f),
        new Vector4(new Vector3(-869.0087f, -2288.229f, -12.73279f), 154.9368f),

        // Metro2 Terminal
        new Vector4(new Vector3(-1038.253f, -2780.244f, 3.639044f), 24.5537f),
        new Vector4(new Vector3(-1024.198f, -2756.043f, -0.1996373f), 184.0614f),
        new Vector4(new Vector3(-1023.987f, -2739.646f, -0.199637f), 179.2697f),
        new Vector4(new Vector3(-1063.831f, -2717.995f, -0.1997508f), 236.4968f),
        new Vector4(new Vector3(-1074.248f, -2733.56f, -0.185106f), 322.0575f),
        new Vector4(new Vector3(-1099.906f, -2738.179f, -8.41013f), 325.8991f),
        new Vector4(new Vector3(-1064.202f, -2689.099f, -8.410073f), 51.42684f),
    ]; 
    Blip SuspectBlip;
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
        SuspectPos = SuspectPositions.UseRandom();
        CalloutPosition = SuspectPos.ToVector3();

        ShowCalloutAreaBlipBeforeAccepting(CalloutPosition, 30f);
        AddMinimumDistanceCheck(20f, CalloutPosition);
        CalloutMessage = "Nude Person In LSIA Metro Station";
        
        Functions.PlayScannerAudio("WE_HAVE CRIME_SUSPICIOUS_PERSON IN_05 AREA_LOS_SANTOS_INTERNATIONAL_02");
        Scenario = Scenario.UseRandom();
        Helper.Log($"Scenario = {Scenario}");

        return base.OnBeforeCalloutDisplayed();
    }

    public override bool OnCalloutAccepted()
    {
        Functions.PlayScannerAudio("RESPOND_CODE_2");
        
        Game.DisplaySubtitle("Go to the metro entrance");

        B_Area = new Blip(CalloutPosition, 60f)
        {
            Color = Color.Yellow,
            Alpha = 0.6f,
            IsRouteEnabled = true,
        };
        
        return base.OnCalloutAccepted();
    }

    public override void Process()
    {
        if (Player.DistanceTo(CalloutPosition) <= 120f && !IsSceneSpawned)
        {
            IsSceneSpawned = true;

            B_Area.DeleteIfExists();

            Suspect = new Ped("a_f_m_fatcult_01", SuspectPos.ToVector3(), SuspectPos.W)
            {
                IsPersistent = true,
                BlockPermanentEvents = true,
                RelationshipGroup = this.BadRelationship,
            };

            SuspectBlip = new Blip(Suspect);
            SuspectBlip.IsFriendly = true;
        }

        if (IsSceneSpawned)
        {
            switch (Scenario)
            {
                case EScenario.None:
                    if (Suspect && Player.DistanceTo2D(Suspect) <= 20f && !IsFight)
                    {
                        IsFight = true;
                        Suspect.Tasks.Wander();
                    }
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

                        Suspect.Tasks.FightAgainstClosestHatedTarget(200f);

                        Game.DisplaySubtitle("The suspect is fleeing!");
                    }
                    break;
            }
        }



        if (Suspect && (Suspect.IsDead || Suspect.IsCuffed))
            this.End();


        this.OnEndPressed();


        base.Process();
    }

    public override void End()
    {
        Game.DisplayNotification("~g~We are Code 4.");

        Suspect.DismissIfExists();
        SuspectBlip.DeleteIfExists();

        base.End();
    }
}
