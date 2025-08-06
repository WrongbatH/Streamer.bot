using System;

public class CPHInline
{
	public bool Execute()
	{
		// !bal || !bal <user> ?
        string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
        string target = args.ContainsKey("input0") && args["input0"] != null ? args["input0"].ToString() : string.Empty;
        
        if (String.IsNullOrEmpty(user)) {
            // user not supplied
            CPH.LogError("User not supplied error");
            CPH.SetArgument("msgOutput", "Error");
            return true;
        }
        
        if (String.IsNullOrEmpty(target)) {
            // target not supplied
            CPH.LogInfo("Target not supplied");
            int userBatbucks = CPH.GetTwitchUserVar<int>(user, "batbucks");
            CPH.SetArgument("msgOutput", $"@{user}'s batbucks: {userBatbucks}");
            return true;
        }

        // target supplied
        CPH.LogInfo($"Target supplied {target}, {user}");
        int targetBatbucks = CPH.GetTwitchUserVar<int>(target, "batbucks");
        CPH.SetArgument("msgOutput", $"@{target}'s batbucks: {targetBatbucks}");
        return true;
	}
}
