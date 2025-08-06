using System;
using System.Collections.Generic;

public class CPHInline
{
	public bool Execute()
	{
		// get args
        string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
		string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
		string isSubscribed = args.ContainsKey("isSubscribed") && args["isSubscribed"] != null ? args["isSubscribed"].ToString() : string.Empty;
		// check if user has been supplied (failsafe)
        if (String.IsNullOrEmpty(user)) {
            CPH.LogError("Redeemer User not supplied for level up");
            CPH.TwitchReplyToMessage("Error (level up). See logs for info.", msgId);
            return true;
        }
        // check if the user is exempt from XP (bots)
        if (-1 < Array.IndexOf(exemptUsers, user.ToLower())){
            CPH.LogInfo("User of XP is bot");
            return true;
        }
        // get user level, xp
        int level = CPH.GetTwitchUserVar<int>(user, "level");
        int xp = CPH.GetTwitchUserVar<int>(user, "XP") + 1;
        // update xp
        CPH.SetTwitchUserVar(user, "XP", xp);
        CPH.LogInfo($"{user} given 1 xp");
        // check for level up
        int requiredXp = (int)Math.Pow(level,2) + 4;
        if (xp <= requiredXp) {
            CPH.LogInfo("not enough XP to level up");
            return true;
        }
        // level up
        CPH.SetTwitchUserVar(user, "level", level + 1);
        CPH.LogInfo($"Leveled up {user}");
        // give batbucks
        int batbucks = CPH.GetTwitchUserVar<int>(user, "batbucks");
        Random rand = new Random();
        int r = rand.Next(1,4);
        // triple if user is sub
        if (isSubscribed.ToLower() == "true"){
            r = r*3;
        }
        CPH.SetTwitchUserVar(user, "batbucks", batbucks + r);
        CPH.LogInfo($"Gave {batbucks + r} bbs to {user}");

        // feedback
        CPH.TwitchReplyToMessage($"@{user} is now level {level + 1}. +{r} batbucks ({batbucks+r})", msgId);
        return true;
	}
}
