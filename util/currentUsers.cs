using System;
using System.Collections.Generic;

public class CPHInline
{
    // id, userNama, display, role, isSubscribed
	public bool Execute()
	{
        // get all users in chat in a confusing file type
		CPH.TryGetArg<List<Dictionary<string, object>>>("users", out List<Dictionary<string, object>> usersInChat);
        // format correctly
        string toBeAdded = "";
		foreach (Dictionary<string, object> userDict in usersInChat)
        {
            toBeAdded = toBeAdded + userDict["id"] + ",";
        }
        // save to global
		CPH.SetGlobalVar("usersCurrentlyInChat", toBeAdded, false);
		return true;
	}
}
