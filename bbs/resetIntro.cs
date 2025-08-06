using System;

public class CPHInline
{
	public bool Execute()
	{
        string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
        string target = args.ContainsKey("input0") && args["input0"] != null ? args["input0"].ToString() : string.Empty;
        string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
		
        // check if I am using the cmd
        if (user.ToLower() != "wrongbat") {
            CPH.TwitchReplyToMessage("You cannot use this.", msgId);
            return true;
        }
        // check if I have put a target
        if (String.IsNullOrEmpty(target)) {
            // target not supplied
            CPH.LogError("target not supplied error");
            CPH.TwitchReplyToMessage("Target not supplied", msgId);
            return true;
        }

        CPH.SetTwitchUserVar(target, "intro", null);
        CPH.TwitchReplyToMessage($"Removed intro for {target}.", msgId);
		return true;
	}
}
