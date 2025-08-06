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
        if (String.IsNullOrEmpty(input)) {
            // input not supplied
            // check if they have an intro set already
            string userIntro = CPH.GetTwitchUserVar<string>(user, "intro");
            // if they have an intro
            if (!String.IsNullOrEmpty(userIntro)){
                CPH.TwitchReplyToMessage($"@{user}'s intro is '{userIntro}'", msgId);
                return true;
            }
            // if no intro set already
            CPH.LogError("Input not supplied error");
            CPH.TwitchReplyToMessage("[5bb] !intro <text>|'clear'", msgId);
            return true;
        }
        if (input.Length > 128) {
            // input too large
            CPH.LogError("Input too large");
            CPH.TwitchReplyToMessage($"@{user} 128 characters max", msgId);
            return true;
        }
        if (input.ToLower() == "clear") {
            // user wants to reset intro
            CPH.SetTwitchUserVar(user, "intro", null);
            CPH.TwitchReplyToMessage($"@{user} has reset their intro", msgId);
            return true;
        }

        // check if user has enough money
        int userBal = CPH.GetTwitchUserVar<int>(user, "batbucks");
        if (userBal < 5) {
            // broke boy detected
            CPH.LogError("User is broke af !input");
            CPH.TwitchReplyToMessage($"@{user} this costs 5bb, you only have {userBal}", msgId);
            return true;
        }
        // spend money
        CPH.SetTwitchUserVar(user, "batbucks", userBal - 5);
        // output
        CPH.SetTwitchUserVar(user, "intro", input);
        CPH.TwitchReplyToMessage($"@{user} set '{input}' as their input message. ({userBal - 5})", msgId);
		return true;
	}
}
