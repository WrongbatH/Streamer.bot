using System;

public class CPHInline
{
	public bool Execute()
	{
        string timerId = "b177700d-b146-4b6b-b06c-b18c8d019b1d";
        CPH.TryGetArg<int>("input0", out int duration);

        // open poll
        CPH.SetGlobalVar("pollActive", true);
        // announce in chat
        CPH.SendMessage($"{duration} 'sprintburst' 'lithe'");
        // wait <seconds>
        CPH.SetTimerInterval(timerId, duration);
        CPH.EnableTimerById(timerId);
		return true;
	}
}
