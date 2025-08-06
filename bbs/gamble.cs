using System;

public class CPHInline
{
	public bool Execute()
	{
        // get user & amountToGamble
        string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
		string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
		string amountToGamble = args.ContainsKey("input0") && args["input0"] != null ? args["input0"].ToString() : string.Empty;
		
        // failsafe
        if (String.IsNullOrEmpty(user)) {
            // user not supplied
            CPH.LogError("User not supplied error");
            CPH.TwitchReplyToMessage("Error with this command", msgId);
            return true;
        } 
        // get user balance
        int userBatbucks = CPH.GetTwitchUserVar<int>(user, "batbucks");

        if (amountToGamble.ToLower() == "all") {
            // user not supplied
            amountToGamble = userBatbucks.ToString();
        }


        // is amountToGamble valid
        int amountToGambleNumber;
        if (!Int32.TryParse(amountToGamble, out amountToGambleNumber)){
            // input is NaN
            CPH.LogError("no number provided for !gamble");
            CPH.TwitchReplyToMessage($"Amount is not valid. Signature: !gamble <number>|all|half", msgId);
            return true;
        }
        if (amountToGambleNumber == 0) {
            CPH.TwitchReplyToMessage($"You can't gamble nothing.", msgId);
            return true;
        }

       
        // check user has enough money to gamble
        if (userBatbucks < amountToGambleNumber){
            CPH.LogError($"{user} does not have enough money!");
            CPH.TwitchReplyToMessage($"You only have {userBatbucks} bbs.", msgId);
            return true;
        }
        // 50/50
        Random rand = new Random();
        int r = rand.Next(0,2);
        int newBal = 0;
        // lose else {win}
        if (r == 1) {
            newBal = userBatbucks - amountToGambleNumber;
            CPH.SetTwitchUserVar(user, "batbucks", newBal);
            // add batbucks to casinoBalance
            int casinoBalance = CPH.GetGlobalVar<int>("casinoBatbucks");
            CPH.SetGlobalVar("casinoBatbucks", casinoBalance + userBatbucks);
            // output
            CPH.TwitchReplyToMessage($"@{user} lost {amountToGambleNumber} to the casino. New balance {newBal}", msgId);
        } else {
            newBal = userBatbucks + amountToGambleNumber;
            CPH.SetTwitchUserVar(user, "batbucks", newBal);
            CPH.TwitchReplyToMessage($"@{user} won {amountToGambleNumber}. New balance {newBal}", msgId);
        }
        return true;
	}
}
