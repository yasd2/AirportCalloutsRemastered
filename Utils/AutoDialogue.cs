namespace AirportCalloutsRemastered.Utils;

internal class AutoDialogue
{
    public bool IsRegistered { get; set; }
    public bool IsStarted { get; set; }
    public GameFiber Gamefiber { get; set; }
    public string[] Dialogue { get; set; }
    public Action Action { get; set; }
    public enum EState
    {
        Null,
        Registered,
        IsRunning,
        EndAction,
        Finished,
    }
    public EState CurrentState { get; set; }

    internal void Register(string[] dialogue, Action endAction = null)
    {
        if (IsRegistered) 
        {
            Helper.Log("Error: A Dialogue is already registered!");
            return; 
        }

        if (dialogue == null) throw new Exception();
        if (dialogue.Length == 0) throw new Exception();

        Helper.Log("Registering dialogue...");

        Dialogue = dialogue;

        if (endAction != null)
        {
            Helper.Log("Registering EndAction...");
            Action = endAction;
        }

        IsRegistered = true;
        CurrentState = EState.Registered;
    }


    /// <summary>
    /// Starts the self-running dialogue. You only need to call this once.
    /// It also does work when calling this in a loop.
    /// </summary>
    internal void Start()
    {
        if (IsStarted) return;

        IsStarted = true;

        CurrentState = EState.IsRunning;

        Gamefiber = GameFiber.StartNew(() =>
        {
        foreach (var text in Dialogue)
        {
            Game.DisplaySubtitle(text);
            GameFiber.Wait(5000);
        }

            if (Action != null)
            {
                Helper.Log("Running AutoDialogue EndAction...");
                CurrentState = EState.EndAction;
                Action();
            }


            Helper.Log("AutoDialogue finished!");
            CurrentState = EState.Finished;
        });
    }


    internal void SafeAbort()
    {
        CurrentState = EState.Null;
        Gamefiber.SafeAbort();
    }
}
