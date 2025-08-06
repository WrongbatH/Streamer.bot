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
		if (String.IsNullOrEmpty(target)) {
            // target not supplied
            CPH.TwitchReplyToMessage($"!vip <target> (steals VIP)", msgId);
            return true;
        }
		// check bal
		int userBal = CPH.GetTwitchUserVar<int>(user, "batbucks");
		if (userBal < 500) {
            CPH.TwitchReplyToMessage($"@{user} VIP steal costs 500. You have {userBal}.", msgId);
            return true;
		}
		
        if (!String.IsNullOrEmpty(target)) {
            // user supplied
			// try VIP target, if success, cost
			bool success1 = CPH.TwitchRemoveVip(target);
			bool success2 = CPH.TwitchAddVip(user);
			if (success1 && success2){
				CPH.SetTwitchUserVar(user, "batbucks", userBal - 500);
				CPH.TwitchAnnounce($"@{user} HAS JUST STOLEN @{target}'s VIP!");
				return true;
			}
        }
		// if theres an issue
		CPH.TwitchReplyToMessage($"Error stealing @{target}'s VIP", msgId);
		return true;
	}
}
