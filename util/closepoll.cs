using System;

public class CPHInline
{
	public bool Execute()
	{
        string SourceName = "Poll";
        string timerId = "b177700d-b146-4b6b-b06c-b18c8d019b1d";
        // disable poll
        CPH.SetGlobalVar("pollActive", false);
        // reset slobs
        CPH.SlobsSetGdiText("Between", SourceName, "");
        CPH.SlobsSetGdiText("Game", SourceName, "");
        // disable timer
        CPH.DisableTimerById(timerId);
        CPH.SendMessage("poll ended");
		return true;
	}
}