using System;

public class CPHInline
{
	public bool Execute()
	{
        int cps = 5; // cost per second

        // get reply message id
        if (!CPH.TryGetArg<string>("msgId", out string msgId)) {
            CPH.LogError("cant get msgId for mute.");
            CPH.SendMessage("error getting msgId - see logs");
            return false;
        }
        if (!CPH.TryGetArg<string>("user", out string user)) {
            CPH.LogError("cant get user for mute.");
            CPH.TwitchReplyToMessage("error getting user - see logs", msgId);
            return false;
        }
		// how long to mute?
        if (!CPH.TryGetArg<string>("input0", out string durationString)) {
            CPH.LogError("can't get input for mute.");
            CPH.TwitchReplyToMessage("cant get input - see logs", msgId);
            return false;
        }
        if (durationString.Length == 0) {
            durationString = "5";
        }
        int duration = int.Parse(durationString);
        // how much will it cost?
        int muteCost = duration * cps;
        // can user afford?
        int userBatbucks = CPH.GetTwitchUserVar<int>(user, "batbucks");
        if (userBatbucks < muteCost) {
            CPH.LogError("user cannot afford mute");
            CPH.TwitchReplyToMessage($"This costs {muteCost}, you only have {userBatbucks}. Try a shorter duration.", msgId);
            return false;
        }
        // deduct money & mute
        CPH.SetTwitchUserVar(user, "batbucks", userBatbucks - muteCost);
        CPH.TwitchReplyToMessage($"{user} muted wrongbat for {duration}s. Enjoy the peace and quiet.", msgId);
        // mute
        CPH.SlobsSetSourceMuteState(CPH.GetGlobalVar<string>("betweenSceneName"), "USB mic", 0);
        // wait duration
        CPH.Wait(duration * 100);
        // unmute
        CPH.SlobsSetSourceMuteState(CPH.GetGlobalVar<string>("betweenSceneName"), "USB mic", 1);
		return true;
	}
}
