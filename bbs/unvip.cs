using System;

public class CPHInline
{
	public bool Execute()
	{
		// get inputs
		string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
		string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
		string target = args.ContainsKey("input0") && args["input0"] != null ? args["input0"].ToString() : string.Empty;
		string isVip = args.ContainsKey("isVip") && args["isVip"] != null ? args["isVip"].ToString() : string.Empty;
		
		// failsafe
        if (String.IsNullOrEmpty(user)) {
            // user not supplied
            CPH.LogError("User not supplied error");
		    CPH.SendMessage($"Error with this command");
            return true;
		}
		// check bal
		int userBal = CPH.GetTwitchUserVar<int>(user, "batbucks");
		if (userBal < 500) {
            CPH.TwitchReplyToMessage($"@{user} unVIP costs 500. You have {userBal}.", msgId);
            return true;
		}
		
        if (!String.IsNullOrEmpty(target)) {
            // user supplied
			// try VIP target, if success, cost
			bool success = CPH.TwitchRemoveVip(target);
			if (success){
				CPH.SetTwitchUserVar(user, "batbucks", userBal - 500);
				CPH.TwitchAnnounce($"@{user} HAS JUST REMOVED @{target}'s VIP! GET SCAMMED");
				return true;
			}
            CPH.TwitchReplyToMessage($"Error removing {target} VIP. Maybe they already aren't VIP?", msgId);
            return true;
        }
		// self VIP

		// check if VIP
		if (isVip.ToLower() == "false") {
            CPH.TwitchReplyToMessage($"@{user} you are already not a VIP.", msgId);
            return true;
		}
		// do money
		CPH.SetTwitchUserVar(user, "batbucks", userBal - 500);
		// UNVIP
		CPH.TwitchRemoveVip(user);
		CPH.TwitchAnnounce($"@{user} HAS JUST REMOVED THEIR OWN VIP. WHAT A WEIRDO.");
		return true;
	}
}
