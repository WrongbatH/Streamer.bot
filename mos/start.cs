using System;

public class CPHInline
{
	public bool Execute()
	{
        // make sure wos/mos isn't running
        while (CPH.GetGlobalVar<bool>("wordsActive") || CPH.GetGlobalVar<bool>("mathsActive")) {
            CPH.LogError("MOS: words/maths is active");
            CPH.Wait(10000);
        }
        // set active
        CPH.SetGlobalVar("mathsActive", true);

		// pick random numbers
        Random rand = new Random();

        int x = rand.Next(1,10);
        // make the formula
        int a = rand.Next(1,10);
        int b = rand.Next(-10,10);
        int c = (x*a) + b;
        string formulaString = $"{a}x {(b >= 0 ? '+' : null)} {b} = {c}";

        // add x
        CPH.SetGlobalVar("mathsX", x);
        
        // set the bounty
        int newBounty = CPH.GetGlobalVar<int>("bountyAmount") + rand.Next(2,6);
        // limit of 30 bb
        if (newBounty > 30) {
            newBounty = 30;
        }
        CPH.SetGlobalVar("bountyAmount", newBounty);

        CPH.SendMessage($"Solve [{formulaString}] for [+{newBounty}bb]!");
        CPH.SlobsSetGdiText(CPH.GetGlobalVar<string>("betweenSceneName"), CPH.GetGlobalVar<string>("slobsTextSourceName"), $"{formulaString}");
        CPH.EnableTimer("MOSend");
		return true;
	}
}
