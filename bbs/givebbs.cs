using System;

public class CPHInline
{
	public bool Execute()
	{
		// get user
        // get target
        string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
		string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
		string target = args.ContainsKey("input0") && args["input0"] != null ? args["input0"].ToString() : string.Empty;
		string amount = args.ContainsKey("input1") && args["input1"] != null ? args["input1"].ToString() : string.Empty;
    
        // failsafe
        if (String.IsNullOrEmpty(user)) {
            // user not supplied
            CPH.LogError("User not supplied error");
            CPH.TwitchReplyToMessage("Error with this command", msgId);
            return true;
        }

        if (String.IsNullOrEmpty(target)) {
            // user not supplied
            CPH.LogError("Target not supplied error");
            CPH.TwitchReplyToMessage("Target is not valid. Signature: !give @<user> <amount>", msgId);
            return true;
        }

        int amountNumber;
        if (!Int32.TryParse(amount, out amountNumber)){
            // input is NaN
            CPH.LogError("no number provided for !give");
            CPH.TwitchReplyToMessage($"Amount is not valid. Signature: !give @<user> <amount>", msgId);
            return true;
        }
        if (amountNumber == 0) {
            CPH.TwitchReplyToMessage($"You can't give nothing.", msgId);
            return true;
        }

        // get balances

        int userBal = CPH.GetTwitchUserVar<int>(user, "batbucks");
        int targetBal = CPH.GetTwitchUserVar<int>(target, "batbucks");

        if (userBal < amountNumber) {
            CPH.LogError("User does not have enough money to !give");
            CPH.TwitchReplyToMessage($"You only have {userBal}.", msgId);
            return true;
        }

        // sub bal from user
        int newUserBal = userBal - amountNumber;
        CPH.SetTwitchUserVar(user, "batbucks", newUserBal);
        // give bal to target
        int newTargetBal = targetBal + amountNumber;
        CPH.SetTwitchUserVar(target, "batbucks", newTargetBal);

        CPH.TwitchReplyToMessage($"@{user} gave {amountNumber} to @{target}. ({newUserBal})", msgId);

		return true;
	}
}
