using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public class CPHInline
{
	public bool Execute()
	{
        if (!CPH.GetGlobalVar<bool>("heistActive")){
			return true;
        }
        // did heist succeed?
        int casinoBatbucks = CPH.GetGlobalVar<int>("casinoBatbucks");

        // add everyones money
        int heistValue = GetHeistValue();

        // percentage of the money in the casino included in the heist is the success percentage
        // heist  = 500bb
        // casino = 1000bb
        // sr = 50%
        long successRate = (heistValue * 100/casinoBatbucks);

        Random rand = new Random();
        int r = rand.Next(0,100);

        if (r < successRate) {
            // success
            Success();
        } else {
            // failure
            Failure();
        }
        // end the heist
        CPH.SetGlobalVar("heistLeader", null);
        CPH.SetGlobalVar("heistActive", false);
        ResetHeistValue();
		return true;
	}

    public bool Success() {
        int casinoBatbucks = CPH.GetGlobalVar<int>("casinoBatbucks");
        string heistLeader = CPH.GetGlobalVar<string>("heistLeader");
        int heistValue = GetHeistValue();
        // get all users contribution
        var users = CPH.GetTwitchUsersVar<int>("heistContribution");
        // organise values to list
        var userArray = users.Select(user => new {
            UserName = user.UserName,
            Value = user.Value
        })
        .Where(user => user.Value > 0)
        .ToList();
        // for each user, divide their profit and add it to their balance.
        foreach (var user in userArray)
        {
            // calculate the user's percentage of winnings
            int percentageOfHeist = user.Value * 100/ heistValue;
            // find the percent of the casino's bal
            int moneyFromCasino = (casinoBatbucks * percentageOfHeist) / 100;
            // give the user the money
            int userBal = CPH.GetTwitchUserVar<int>(user.UserName, "batbucks");
            CPH.SetTwitchUserVar(user.UserName, "batbucks", userBal + moneyFromCasino);
        }
        // reset casino money
        CPH.SetGlobalVar("casinoBatbucks", 0);
        // announcement
        CPH.TwitchAnnounce($"@{heistLeader} and helpers have WON {casinoBatbucks} from the CASINO! Check your balance to see your winnings!");
		return true;
    }
    
    public bool Failure() {
        string heistLeader = CPH.GetGlobalVar<string>("heistLeader");
        int heistValue = GetHeistValue();
        int casinoBatbucks = CPH.GetGlobalVar<int>("casinoBatbucks");
        CPH.SetGlobalVar("casinoBatbucks", casinoBatbucks + heistValue);
        CPH.TwitchAnnounce($"@{heistLeader}'s heist has FAILED! Collectively you lost {heistValue} to the casino");
		return true;
    }

    public int GetHeistValue() {
        // get all heist contributions
        var users = CPH.GetTwitchUsersVar<int>("heistContribution");
        // organise values to list
        var userArray = users.Select(user => new {
            Value = user.Value
        })
        .ToList();
        // get only heisters
        int heistValue = 0;
        foreach (var u in userArray)
        {
            // add the total heist value
            heistValue += u.Value;
        }
        return heistValue;
    }
    public bool ResetHeistValue() {
        // get all heist contributions
        var users = CPH.GetTwitchUsersVar<int>("heistContribution");
        // organise values to list
        var userArray = users.Select(user => new {
            UserName = user.UserName,
            Value = user.Value
        })
        .Where(u => u.Value > 0)
        .ToList();
        // reset
        foreach (var user in userArray)
        {
            // reset their heist contributions
            CPH.SetTwitchUserVar(user.UserName, "heistContribution", 0);
        }
        return true;
    }
}
