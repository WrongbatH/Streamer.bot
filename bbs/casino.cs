using System;

public class CPHInline
{
	public bool Execute()
	{
        // get user & amountToGamble
        string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;

        int casinoBatbucks = CPH.GetGlobalVar<int>("casinoBatbucks");

        CPH.TwitchReplyToMessage($"The casino has {casinoBatbucks} batbucks", msgId);
        return true;
	}
}
