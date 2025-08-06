using System;

public class CPHInline
{
	public bool Execute()
	{
        string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
        string user = args.ContainsKey("input0") && args["input0"] != null ? args["input0"].ToString() : null;
        string amountToAddString = args.ContainsKey("input1") && args["input1"] != null ? args["input1"].ToString() : null;

        int amountToAdd;
        if (!Int32.TryParse(amountToAddString, out amountToAdd))
        {
            // input2 is NaN
            CPH.LogError("no number provided for !setbb");
            CPH.TwitchReplyToMessage("!setbb <user> <amount>", msgId);
            return true;
        }

        if (user.ToLower() == "casino") {
            CPH.SetGlobalVar("casinoBatbucks", amountToAdd);
            CPH.TwitchReplyToMessage($"Set casinos bat bucks to {amountToAdd}", msgId);
            return true;
        }
        // set to that amount
        CPH.SetTwitchUserVar(user, "batbucks", amountToAdd);

        CPH.TwitchReplyToMessage($"Set @{user}'s bat bucks balance to {amountToAdd}", msgId);
		return true;
	}
}
