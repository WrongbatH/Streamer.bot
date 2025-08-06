using System;

public class CPHInline
{
	public bool Execute()
	{
		// does user have 50 bbs
		int cost = 50;
		string audioPath = "C:/Users/josep/Desktop/code/streamerbot/audio/jumpscare.mp3";

        // get user balance
        CPH.TryGetArg<string>("user", out string user);
        int userBatbucks = CPH.GetTwitchUserVar<int>(user, "batbucks");
		if (userBatbucks < cost) {
            CPH.SendMessage($"This costs [{cost}] you only have ({userBatbucks})");
            return true;
		}
		// take away 50 bbs
        CPH.SetTwitchUserVar(user, "batbucks", userBatbucks - cost);
		// play audio
		CPH.PlaySound(audioPath);
        CPH.SendMessage($"{user} played jumpscare [-{cost}] ({userBatbucks - cost})");
		return true;
	}
}
