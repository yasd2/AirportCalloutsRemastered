using LSPD_First_Response.Mod.API;
using LSPD_First_Response.Mod.Callouts;
using Rage;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Object = Rage.Object;
using AirportCalloutsRemastered.Utils;

namespace AirportCalloutsRemastered.Callouts;

public abstract class BaseCallout : Callout
{
    // All Lists
    protected List<Blip> AllBlips { get; set; } = [];
    protected List<Ped> AllPeds { get; set; } = [];
    protected List<Vehicle> AllVehicles { get; set; } = [];
    protected List<Object> AllObjects { get; set; } = [];
    protected List<Entity> AllEntities { get; set; } = [];


    // Dialogue Systems
    //internal AudioDialogueSystem AudioDialogueSystem { get; set; } = new AudioDialogueSystem();
    //internal DialogueSystem DialogueSystem { get; set; } = new DialogueSystem();

    // Relationship Groups
    protected RelationshipGroup BadRelationship = new RelationshipGroup("BAD");
    protected RelationshipGroup GoodRelationship = new RelationshipGroup("GOOD");

    // Andere Felder
    internal LHandle Pursuit { get; set; }
    //protected MCPursuit MCPursuit { get; set; } = new MCPursuit();

    internal static Ped Player => Game.LocalPlayer.Character;

    internal bool IsSceneSpawned { get; set;  }

    internal Blip B_Area { get; set; }



    protected enum EBaseAction
    {
        Ignore,
        Surrender,
        FleeOnFoot,
        FleeInVehicle,
        FistFight,
        KnifeFight,
        GunFight,
    }
    protected EBaseAction BaseAction { get; set; } = EBaseAction.FleeOnFoot;




    public override bool OnBeforeCalloutDisplayed()
    {
        Helper.Log($"{FriendlyName} is prepared.");

        return base.OnBeforeCalloutDisplayed();
    }

    public override void OnCalloutNotAccepted()
    {
        Helper.Log($"Callout {FriendlyName} was not accepted.");
        base.OnCalloutNotAccepted();
    }

    public override bool OnCalloutAccepted()
    {
        Helper.Log($"{FriendlyName} has been accepted.");

        SetupRelationshipGroups();

        return base.OnCalloutAccepted();
    }


    protected virtual Vector3 GetDefaultSpawnPoint() =>
        World.GetNextPositionOnStreet(Player.Position.Around(500f));




    public override void Process()
    {
        base.Process();
    }


    public override void End()
    {
        Helper.Log($"Callout {FriendlyName} ended.");

        //MCPursuit.ForceEnd();
        if (Pursuit != null && Functions.IsPursuitStillRunning(Pursuit)) Functions.ForceEndPursuit(Pursuit);

        B_Area.DeleteIfExists();

        base.End();
    }


    protected void SetupRelationshipGroups()
    {
        BadRelationship.SetRelationshipWith(GoodRelationship, Relationship.Hate);
        GoodRelationship.SetRelationshipWith(BadRelationship, Relationship.Hate);


        if (Player.Exists())
        {
            BadRelationship.SetRelationshipWith(Player.RelationshipGroup, Relationship.Hate);
            GoodRelationship.SetRelationshipWith(Player.RelationshipGroup, Relationship.Like);
        }
    }


    protected void OnEndPressed(Action action = null)
    {
        if (Game.IsKeyDown(Keys.End))
        {
            Helper.Log("Player pressed End");

            action?.Invoke();

            this.End();
        }
    }


    protected void DeleteAll()
    {
        AllPeds.DeleteAll();

        AllVehicles.DeleteAll();

        AllBlips.DeleteAll();

        AllObjects.DeleteAll();
    }


    protected void DismissAllDeleteRest()
    {
        AllPeds.DismissAll();

        AllVehicles.DismissAll();

        AllBlips.DeleteAll();

        AllObjects.DismissAll();
    }
}