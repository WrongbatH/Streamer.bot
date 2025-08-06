using System;

public class CPHInline
{
	public bool Execute()
	{
        CPH.TryGetArg<string>("user", out string user);
        CPH.TryGetArg<string>("msgId", out string msgId);
		// get a list of all users in chat
        string userIdString = CPH.GetGlobalVar<string>("usersCurrentlyInChat", false);
        string[] userIds = userIdString.Split(',');
        // foreach user, if mod, + bbs
        string message = $"@{user} fed the mods! eat eat ";
        foreach (string userId in userIds) {
            TwitchUserInfoEx userInfo = CPH.TwitchGetExtendedUserInfoById(userId);
            if (userInfo.IsModerator) {
                int amount = 10;
                if (userInfo.IsSubscribed) {
                    amount = amount * 2;
                } else if (userInfo.IsVip) {
                    amount = (amount * 3) / 2;
                }
                int userBatbucks = CPH.GetTwitchUserVar<int>(user, "batbucks");
                CPH.SetTwitchUserVar(user, "batbucks", userBatbucks + amount);
                message = message + $"({userInfo.UserName} [+{amount}]bbs) ";
            }
        }
        // send update
        CPH.TwitchReplyToMessage(message, msgId);
		return true;
	}
}
