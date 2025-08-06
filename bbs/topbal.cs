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
		var users = CPH.GetTwitchUsersVar<int>("batbucks");
		// organise values to list
		var userArray = users.Select(user => new {
            Username = user.UserName,
            Value = user.Value
        }).ToList();
        // sort the list with linq
        var sortedUsers = userArray.OrderByDescending(u => u.Value).Take(5).ToList();
        // build the top bal message
        string msgContent = "";
        int i = 1;
        foreach (var user in sortedUsers)
        {
            if (i < 6) {
                msgContent += $"({i}) {user.Username} - {user.Value} \n";
            }
            i++;
        }
		// send message
        CPH.TwitchReplyToMessage($"{msgContent}", msgId);
		
		return true;
	}
}
