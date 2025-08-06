using System;

public class CPHInline
{
	public bool Execute()
	{
		// your main code goes here
        string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
		string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
		string target = args.ContainsKey("input0") && args["input0"] != null ? args["input0"].ToString() : string.Empty;

        // failsafe
        if (String.IsNullOrEmpty(user)) {
            // user not supplied
            CPH.LogError("User not supplied error");
		    CPH.TwitchReplyToMessage($"Error with this command", msgId);
            return true;
        }
        // sig
        if (String.IsNullOrEmpty(target)) {
            // target not supplied
		    CPH.TwitchReplyToMessage($"!steal <target> [More likely to succeed on richer targets. Lose some bbs on failure]", msgId);
            return true;
        }
        // target provided
        int targetBal = CPH.GetTwitchUserVar<int>(target, "batbucks");
        int userBal = CPH.GetTwitchUserVar<int>(user, "batbucks");
        if (targetBal == 0) {
            CPH.TwitchReplyToMessage($"{target} has no money to steal!", msgId);
            return true;
        }
        // attempt to steal money
        int successPercentage = 50;
        // if target has <100. Fail and charge random amount
        if (targetBal < 100) {
            successPercentage = 25;
        }
        // if target has >1000. Succeed 75%
        if (targetBal > 1000) {
            successPercentage = 75;
        }
        // else 50/50
        // generate random number
        Random rand = new Random();
        int r = rand.Next(0,100);
        if (r < successPercentage) {
            // success
            // steal between 5 and 40% of the targets balance
            CPH.LogInfo($"{user} stole from {target}");
            r = rand.Next(5,40);
            int amountToSwap = ( targetBal / 100 ) * r; //percentages with ints
            CPH.SetTwitchUserVar(user, "batbucks", userBal + amountToSwap);
            CPH.SetTwitchUserVar(target, "batbucks", targetBal - amountToSwap);
            CPH.TwitchReplyToMessage($"@{user} has stolen {amountToSwap} from @{target}!", msgId);
            return true;
        }
        // fail
        CPH.LogInfo($"{user} failed steal from {target}");
        r = rand.Next(5,20);
        int amountToLose = ( userBal / 100 ) * r; //percentages with ints
        CPH.SetTwitchUserVar(user, "batbucks", userBal - amountToLose);
        CPH.TwitchReplyToMessage($"@{user} has failed to steal from @{target}! They lost {amountToLose} in the process.", msgId);
		return true;
	}
}
