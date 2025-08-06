using System;

public class CPHInline
{
	public bool Execute()
	{
        CPH.TryGetArg("user", out string user);
        CPH.TryGetArg("msgId", out string msgId);
        CPH.TryGetArg("rawInput", out string input);

        if (user == "") {
            CPH.TwitchReplyToMessage("Error", msgId);
        }

        int deposit;
        if (!Int32.TryParse(input, out deposit)) {
            CPH.TwitchReplyToMessage("Not a number", msgId);
            return true;
        }

        int userBatbucks = CPH.GetTwitchUserVar<int>(user, "batbucks");
        int userBankedbucks = CPH.GetTwitchUserVar<int>(user, "bankedbucks");

        if (userBatbucks < deposit) {
            CPH.TwitchReplyToMessage($"You only have {userBatbucks}.", msgId);
            return true;
        }

        CPH.SetTwitchUserVar(user, "bankedbucks", userBankedbucks + deposit);
        CPH.SetTwitchUserVar(user, "batbucks", userBatbucks - deposit);

        CPH.TwitchReplyToMessage($"@{user} deposited {deposit}. <{userBankedbucks + deposit}>", msgId);
        return true;
    }
}
