using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public class CPHInline
{
    public bool Execute() {
        string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
        if (!CPH.GetGlobalVar<bool>("heistActive")){
            // if no heist active
            return Setup();
        }
        if (CPH.GetTwitchUserVar<int>(user, "heistContribution") > 0) {
            // if user is already in the heist
            return Joined();
        }
        return Join();
    }
    public bool Setup()
    {
        string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
        string amount = args.ContainsKey("input0") && args["input0"] != null ? args["input0"].ToString() : string.Empty;
        string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
        // validate
        int amountForHeist;
        if (!Int32.TryParse(amount, out amountForHeist))
        {
            // amount is NaN
            CPH.LogError("no number provided for !heist");
            CPH.TwitchReplyToMessage("!heist <amount> (minimum 500)", msgId);
            return true;
        }
        // can afford it?
        int userBal = CPH.GetTwitchUserVar<int>(user, "batbucks");
        if (userBal < 500) {
            CPH.TwitchReplyToMessage($"It will cost you at least [500] to do a heist! You only have ({userBal})", msgId);
            return true;
        }
        if (amountForHeist < 500) {
            CPH.TwitchReplyToMessage($"It will cost you at least [500] to do a heist!", msgId);
            return true;
        }
        if (userBal < amountForHeist) {
            CPH.TwitchReplyToMessage($"You don't have {amountForHeist}! You only have ({userBal})", msgId);
            return true;
        }
        // take money
        CPH.SetTwitchUserVar(user, "batbucks", userBal - amountForHeist);
        // set heistContribution
        CPH.SetTwitchUserVar(user, "heistContribution", amountForHeist);
        // set active
        CPH.SetGlobalVar("heistActive", true);
        // set heist leader
        CPH.SetGlobalVar("heistLeader", user);
        // make announcement
        CPH.TwitchAnnounce($"@{user} IS STARTING A HEIST. Type !heist <amount> to join! (min 100)", true);
        return true;
    }
    public bool Join() {
        string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
        string amount = args.ContainsKey("input0") && args["input0"] != null ? args["input0"].ToString() : string.Empty;
        string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
        // validate
        int amountForHeist;
        if (!Int32.TryParse(amount, out amountForHeist))
        {
            // input2 is NaN
            CPH.LogError("no number provided for !heist");
            CPH.TwitchReplyToMessage("!heist <amount> (minimum 100)", msgId);
            return true;
        }
        // get heist leader
        // string heistLeader = CPH.GetGlobalVar<string>("heistLeader");
        // if (user.ToLower() == heistLeader.ToLower()) {
        //     CPH.TwitchReplyToMessage("You cannot join your own heist", msgId);
        //     return true;
        // }
        // take money
        int userBal = CPH.GetTwitchUserVar<int>(user, "batbucks");
        if (userBal < 100) {
            CPH.TwitchReplyToMessage($"It will cost you at least [100] to join a heist! You only have ({userBal})", msgId);
            return true;
        }
        if (amountForHeist < 100) {
            CPH.TwitchReplyToMessage($"It will cost you at least [100] to join a heist!", msgId);
            return true;
        }
        if (userBal < amountForHeist) {
            CPH.TwitchReplyToMessage($"You don't have {amountForHeist}! You only have ({userBal})", msgId);
            return true;
        }
        // take money
        CPH.SetTwitchUserVar(user, "batbucks", userBal - amountForHeist);
        // set heistContribution
        CPH.SetTwitchUserVar(user, "heistContribution", amountForHeist);
        // testing
        CPH.TwitchReplyToMessage($"{user} has joined the heist for [{amountForHeist}] ({userBal})", msgId);
        return true;
    }
    public bool Joined() {
        string user = args.ContainsKey("user") && args["user"] != null ? args["user"].ToString() : string.Empty;
        string amount = args.ContainsKey("input0") && args["input0"] != null ? args["input0"].ToString() : string.Empty;
        string msgId = args.ContainsKey("msgId") && args["msgId"] != null ? args["msgId"].ToString() : string.Empty;
        // get all heist contributions
        var users = CPH.GetTwitchUsersVar<int>("heistContribution");
        // organise values to list
        var userArray = users.Select(user => new {
            Username = user.UserName,
            Value = user.Value
        }).ToList();
        // get only heisters
        var heisters = userArray.Where(user => user.Value != null).Select(user => user);
        string heistersString = "";
        int heistValue = 0;
        foreach (var u in heisters)
        {
            // add all usernames to a list
            if(heistersString == "") {
                heistersString = u.Username;
            } else {
                heistersString += ("," + u.Username);
            }
            // add the total heist value
            heistValue += u.Value;
        }
        CPH.TwitchReplyToMessage($"Heist Value: {heistValue} || Current heisters: {heistersString} ", msgId);
        return true;
    }
}
