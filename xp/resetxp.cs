using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
public class CPHInline
{
	public bool Execute()
	{
		string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
		// get all batbucks var values
		var users = CPH.GetTwitchUsersVar<int>("XP");
		// organise values to list
		var userNameArray = users.Select(user => user.UserName).ToList();

        // build the top bal message
        string msgContent = "";
        int i = 0;
        foreach (var user in userNameArray)
        {
            CPH.SetTwitchUserVar(user, "XP", 0);
            CPH.SetTwitchUserVar(user, "level", 0);
            i++;
        }
		// send message
        CPH.TwitchReplyToMessage($"Reset {i} persons XP", msgId);
		
		return true;
	}
}
