using System;

public class CPHInline
{
	public bool Execute()
	{
		// get user & input
        string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
		string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
		string input = args.ContainsKey("rawInput") && args["rawInput"] != null ? args["rawInput"].ToString() : string.Empty;
    
        // failsafe
        if (String.IsNullOrEmpty(user)) {
            // user not supplied
            CPH.LogError("User not supplied error");
            CPH.TwitchReplyToMessage("Error with this command", msgId);
            return true;
        }

        // check if user has enough money
        int userBal = CPH.GetTwitchUserVar<int>(user, "batbucks");
        if (userBal < 10000) {
            // broke boy detected
            CPH.LogError("Not enough money !p100");
            CPH.TwitchReplyToMessage($"@{user} this costs 10000bb, you only have {userBal}", msgId);
            return true;
        }
        // spend money
        CPH.SetTwitchUserVar(user, "batbucks", userBal - 10000);
        // output
        CPH.SetTwitchUserVar(user, "intro", input);
        CPH.TwitchReplyToMessage($"P100 chosen by @{user}({userBal - 10000})", msgId);
		return true;
	}
}
