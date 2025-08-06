using System;

public class CPHInline
{
	public bool Execute()
	{
        // get user
		string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
		string isSubscribed = args.ContainsKey("isSubscribed") && args["isSubscribed"] != null ? args["isSubscribed"].ToString() : string.Empty;

        // failsafe
        if (String.IsNullOrEmpty(user)) {
            // user not supplied
            CPH.LogError("User not supplied error");
		    CPH.SendMessage($"Error with this command");
            return true;
        }
        // get value
		int userBal = CPH.GetTwitchUserVar<int>(user, "batbucks");
		int toAdd = 10;
        if (isSubscribed.ToLower() == "true"){
            toAdd = 20;
        }
		CPH.SetTwitchUserVar(user, "batbucks", userBal + toAdd);
		CPH.SendMessage($"@{user} redeemed +10bbs ({userBal + toAdd})");
		return true;
	}
}
