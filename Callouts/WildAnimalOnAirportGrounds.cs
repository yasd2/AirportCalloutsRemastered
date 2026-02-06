using AirportCalloutsRemastered.Callouts;
using AirportCalloutsRemastered.Utils;
using LSPD_First_Response.Mod.API;
using LSPD_First_Response.Mod.Callouts;
using Rage;
using System;

namespace AirportCallouts.Callouts;

[CalloutInfo("AP.WildAnimalOnGrounds", CalloutProbability.Medium)]
public class WildAnimalOnAirportGrounds : BaseCallout
{
    Ped Animal, AnimalMan;
    Blip BlipSuspect1;
    bool ShowPickUpMessage, DoneWithHelp;
    Vehicle AnimalVan;
    Vector3 SpawnPoint1, AnimalVanPos, AnimalManPos;
    Random rnd = new Random();

    public override bool OnBeforeCalloutDisplayed()
    {
        this.SpawnPoint1 = new Vector3(-1032f, -3325f, 14f);
        this.AnimalManPos = new Vector3(-1034.35f, -2389.803f, 15f);
        this.AnimalVanPos = World.GetNextPositionOnStreet(Player.Position.Around(250f));

        this.ShowCalloutAreaBlipBeforeAccepting(this.SpawnPoint1, 30f);
        this.AddMinimumDistanceCheck(20f, this.SpawnPoint1);
        this.CalloutMessage = "Wild Animal On Airport Grounds";
        this.CalloutPosition = this.SpawnPoint1;
        Functions.PlayScannerAudio("WE_HAVE A_AIRCALL WILD_AIRCALL ANIMAL_AIRCALL ON_01 AIRPORT_AIRCALL GROUNDS_AIRCALL");

        return base.OnBeforeCalloutDisplayed();
    }

    public override bool OnCalloutAccepted()
    {
        Functions.PlayScannerAudio("RESPOND_CODE_3");
        switch (this.rnd.Next(1, 5))
        {
            case 1:
                this.Animal = new Ped("A_C_DEER", this.SpawnPoint1, 140f);
                break;
            case 2:
                this.Animal = new Ped("A_C_BOAR", this.SpawnPoint1, 140f);
                break;
            case 3:
                this.Animal = new Ped("A_C_COYOTE", this.SpawnPoint1, 140f);
                break;
            case 4:
                this.Animal = new Ped("A_C_CAT_01", this.SpawnPoint1, 140f);
                break;
        }

        this.AnimalVan = new Vehicle("SPEEDO", this.AnimalVanPos, 152.41f);
        this.AnimalMan = new Ped("s_m_m_ammucountry", this.AnimalManPos, 1f);
        this.AnimalMan.WarpIntoVehicle(this.AnimalVan, -1);
        Animal.IsPersistent = true;
        this.Animal.KeepTasks = true;
        this.Animal.Tasks.Wander();
        this.BlipSuspect1 = Animal.AttachBlip();
        this.BlipSuspect1.IsFriendly = false;

        return base.OnCalloutAccepted();
    }

    public override void Process()
    {
        if (Player.DistanceTo(Animal) < 16f && !ShowPickUpMessage)
        {
            Game.DisplayHelp("Subdue the ~r~'The Animal'~w~!");
            ShowPickUpMessage = true;
        }

        if (Animal && Animal.IsDead)
            this.End();


        this.OnEndPressed();


        base.Process();

    }

    public override void End()
    {
        Game.DisplayNotification("~g~We're Code 4.");

        Animal.DismissIfExists();
        BlipSuspect1.DeleteIfExists();
        AnimalMan.DismissIfExists();
        AnimalVan.DismissIfExists();

        base.End();
    }
}
