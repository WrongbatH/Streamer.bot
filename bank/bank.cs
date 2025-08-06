using System;

public class CPHInline
{
	public bool Execute()
	{
        CPH.TryGetArg("user", out string user);
        CPH.TryGetArg("msgId", out string msgId);

        if (rawInput != ""){
            return true;
        }

        if (!user) {
            CPH.TwitchReplyToMessage("Error", msgId);
        }

        int userBankedBucks = CPH.GetUserVar<int>(user, "bankedbucks");

        if (userBankedBucks == 0) {
            CPH.TwitchReplyToMessage("Your bank is empty - Try '!bank add <amount>' to save some money.", msgId);
        } else {
            CPH.TwitchReplyToMessage($"@{user} has {userBankedBucks} in the bank! 🏦", msgId);
        }

        return true;
	}
}
