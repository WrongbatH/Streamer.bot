using System;

public class CPHInline
{
	public bool Execute()
	{
        string user = args.ContainsKey("input0") && args["input0"] != null ? args["input0"].ToString() : null;
        string amountToAddString = args.ContainsKey("input1") && args["input1"] != null ? args["input1"].ToString() : null;
        int amountToAdd;
        if (!Int32.TryParse(amountToAddString, out amountToAdd))
        {
            // input2 is NaN
            CPH.LogError("no number provided for !addbatbucks");
            CPH.SetArgument("msgOutput", $"Amount is not valid. Signature: !addbbs @<user> <amount>");
            return true;
        }
        // get the users current value of wings
        int batbucks = CPH.GetTwitchUserVar<int>(user, "batbucks");
        CPH.LogInfo($"{batbucks} added to {user}'s batbucksbalance");

        // set to that amount + amountToAdd
        CPH.SetTwitchUserVar(user, "batbucks", batbucks + amountToAdd);

        CPH.SetArgument("msgOutput", $"Added {amountToAdd} to @{user}'s bat bucks balance ({batbucks + amountToAdd})");
		return true;
	}
}
