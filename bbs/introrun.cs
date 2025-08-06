using System;

public class CPHInline
{
	public bool Execute()
	{	
		string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
		string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
		// failsafe
        if (String.IsNullOrEmpty(user)) {
            // user not supplied
            CPH.LogError("User not supplied error");
            CPH.TwitchReplyToMessage("Error with this command (intro)", msgId);
            return true;
        }
		// does user have intro set
		string userIntro = CPH.GetTwitchUserVar<string>(user, "intro");
		// escape if they don't have anything set
		if (String.IsNullOrEmpty(userIntro)) { return true; }
		// output their intro
    	CPH.LogInfo($"{user} sent intro");
        CPH.TwitchReplyToMessage($"{userIntro}", msgId);
		return true;
	}
}
