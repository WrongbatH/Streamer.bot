using System;

public class CPHInline
{
	public bool Execute()
	{
		// your main code goes here#
		string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
		string isSubscribed = args.ContainsKey("isSubscribed") && args["isSubscribed"] != null ? args["isSubscribed"].ToString() : string.Empty;
		
		if (String.IsNullOrEmpty(user)) {
            // user not supplied
            CPH.LogError("User not supplied error");
            CPH.SendMessage("Error with this command");
            return true;
        }

		int userBal = CPH.GetTwitchUserVar<int>(user, "batbucks");
		int toAdd = 5;
		if (isSubscribed.ToLower() == "true"){
            toAdd = 15;
        }
		CPH.SetTwitchUserVar(user, "batbucks", userBal + toAdd);
		CPH.SendMessage($"Conrgats on first @{user}. +5bbs ({userBal + toAdd})");
        
		return true;
	}
}
