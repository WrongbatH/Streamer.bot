using System;

public class CPHInline
{
	public bool Execute()
	{
		// if theres no challenge, do nothing
        if (!CPH.GetGlobalVar<bool>("wordsActive")) {
            return true;
        }
        // otherwise get input and determine if it's correct
        string guess = args.ContainsKey("messageStripped") && args["messageStripped"] != null ? args["messageStripped"].ToString() : string.Empty;
		string selectedWord = CPH.GetGlobalVar<string>("selectedWord");
        // if incorrect
        if (selectedWord.ToLower() != guess.ToLower()){
            return true;
        }
        // then disable words if it's correct
        CPH.SetGlobalVar("wordsActive", false);
        // get user
        string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
        // give reward
        int userBal = CPH.GetTwitchUserVar<int>(user, "batbucks");
        int bountyAmount = CPH.GetGlobalVar<int>("bountyAmount");
        // double if user is a sub
        string isSubscribed = args.ContainsKey("isSubscribed") && args["isSubscribed"] != null ? args["isSubscribed"].ToString() : string.Empty;
		if (isSubscribed.ToLower() == "true") {
            bountyAmount = bountyAmount*2;
        }
        CPH.SetTwitchUserVar(user, "batbucks", userBal + bountyAmount);
        // reset bounty
        CPH.SetGlobalVar("bountyAmount", 0);
        // output
        string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
		CPH.TwitchReplyToMessage($"{user} got the correct word! [+{bountyAmount}] ({userBal + bountyAmount})", msgId);
		return true;
	}
}
