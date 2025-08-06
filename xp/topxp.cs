using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public class CPHInline
{
	public bool Execute()
	{
		var users = CPH.GetTwitchUsersVar<int>("level");
		
		var userArray = users.Select(user => new {
            Username = user.UserName,
            Value = user.Value
        }).ToList();
        
        var sortedUsers = userArray.OrderByDescending(u => u.Value).Take(5).ToList();

        string msgContent = "";
        int i = 1;
        foreach (var user in sortedUsers)
        {
            if (i < 6) {
                msgContent += $"({i}) {user.Username} - {user.Value} \n";
            }
            i++;
        }
				
		CPH.SendMessage($"{msgContent}");
		
		return true;
	}
}
