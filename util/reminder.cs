using System;

public class CPHInline
{
    private Random rng = new Random();
	public bool Execute()
	{
        // read random line
        if (!CPH.TryGetArg<string>("text", out string text)) {
            CPH.LogInfo("Unable to get message text");
            CPH.SendMessage("This command failed (1).");
            return false;
        }
        CPH.SendMessage(text);
		// your main code goes here
		return true;
	}
}
