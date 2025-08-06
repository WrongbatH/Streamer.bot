using System;
using System.IO;
using System.Collections.Generic;

public class CPHInline
{
	public bool Execute()
	{
        string guess = args.ContainsKey("messageStripped") && args["messageStripped"] != null ? args["messageStripped"].ToString() : string.Empty;
        string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
        string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
        CPH.TryGetArg<bool>("isSubscribed", out bool isSubscribed);
        CPH.TryGetArg<bool>("isVip", out bool isVip);
        string[] exemptUsers = {"rightbat", "cloudbot", "streamlabs","frostytoolsdotcom","streamelements"};

        if (String.IsNullOrEmpty(user)) {
            CPH.LogError("Redeemer User not supplied for level up");
            CPH.TwitchReplyToMessage("Error (level up). See logs for info.", msgId);
            return true;
        }

        // check if the user is exempt from XP (bots)
        bool doXp = true;
        if (-1 < Array.IndexOf(exemptUsers, user.ToLower())){
            doXp = false;
        }

        // XP //
        if (doXp){
            // get user level, xp
            int level = CPH.GetTwitchUserVar<int>(user, "level");
            int xp = CPH.GetTwitchUserVar<int>(user, "XP") + 1;
            // update xp
            CPH.SetTwitchUserVar(user, "XP", xp);
            CPH.LogInfo($"{user} given 1 xp");
            // level up?
            int requiredXp = (int)Math.Pow(level,2) + 4;
            if (xp >= requiredXp) {
                // level up
                CPH.SetTwitchUserVar(user, "level", level + 1);
                CPH.LogInfo($"Leveled up {user}");
                // give batbucks
                int batbucks = CPH.GetTwitchUserVar<int>(user, "batbucks");
                Random rand = new Random();
                int r = level;
                // additives
				if (isSubscribed) {
					r = r + r;
				} else if (isVip) {
					r = r + (r / 2);
				}
                CPH.SetTwitchUserVar(user, "batbucks", batbucks + r);
                CPH.LogInfo($"Gave {batbucks + r} bbs to {user}");

                // feedback
                CPH.TwitchReplyToMessage($"@{user} is now level {level + 1}. +{r} batbucks ({batbucks+r})", msgId);
            }
        }

        // GUESSING GAME //
        if (CPH.GetGlobalVar<bool>("guessActive")) {
            string guessAnswer = CPH.GetGlobalVar<string>("guessAnswer");
            // if correct
            if (guessAnswer.ToLower() == guess.ToLower()){
                // then disable words if it's correct
                CPH.SetGlobalVar("guessActive", false);
                // give reward
                int userBal = CPH.GetTwitchUserVar<int>(user, "batbucks");
                int bountyAmount = CPH.GetGlobalVar<int>("bountyAmount");
                // double if user is a sub
				if (isSubscribed) {
					bountyAmount = bountyAmount + bountyAmount;
				} else if (isVip) {
					bountyAmount = bountyAmount + (bountyAmount / 2);
				}
                CPH.SetTwitchUserVar(user, "batbucks", userBal + bountyAmount);
                // reset bounty
                CPH.SetGlobalVar("bountyAmount", 0);
                // output
                CPH.TwitchReplyToMessage($"{user} guessed correctly! [+{bountyAmount}] ({userBal + bountyAmount})", msgId);
                // update slobs
                if (File.Exists(@$"C:\Users\josep\Desktop\code\streamerbot\pokemon\pokemon.jpg")){
                    File.Delete(@$"C:\Users\josep\Desktop\code\streamerbot\pokemon\pokemon.jpg");
                }
                CPH.SlobsSetGdiText(CPH.GetGlobalVar<string>("betweenSceneName"), CPH.GetGlobalVar<string>("slobsTextSourceName"), $"{user}");
                CPH.Wait(5000);
                CPH.SlobsSetGdiText(CPH.GetGlobalVar<string>("betweenSceneName"), CPH.GetGlobalVar<string>("slobsTextSourceName"), "");
            }
        }
        
        // POLL //
        if (CPH.GetGlobalVar<bool>("pollActive")) {
            CPH.TryGetArg<string>("messageStripped", out string messageStripped);
            CPH.TryGetArg<string>("input0", out string input0);
            bool isOneWord = messageStripped == input0;
            if (isOneWord) {
                // get list
                string pollAnswersString = CPH.GetGlobalVar<string>("pollAnswers");
                // add to list
                string newPollAnswersString = pollAnswersString + $",{messageStripped}";
                // set list
                CPH.SetGlobalVar("pollAnswers", newPollAnswersString);

                // split the list into a list
                List<string> pollAnswers = newPollAnswersString.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                // get the top 5 in rank order
                new List<object> ranked {};
                // { Value = word, Amount = number }
                foreach (var answer in pollAnswers)
                {
                    var a = ranked.First(o => o.Value == answer.ToLower())
                    if (a != null) {
                        a.Amount += 1;
                    } else {
                        ranked.Add({
                            Value = answer,
                            Amount = 1,
                        });
                    }
                }
                // order
                var top5 = ranked.OrderByDescending( o => o.Amount ).Take(5).ToList();
                // build output
                string output = "";
                foreach (var answer in top5) {
                    output += answer + " ";
                }
                // edit the "poll" text attribute on slobs
                CPH.SlobsSetGdiText("Between", SourceName, $"{result.value}");
            }
        }

        return true;
	}
}
