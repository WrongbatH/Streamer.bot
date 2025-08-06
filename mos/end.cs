using System;

public class CPHInline
{
	public bool Execute()
	{
        // if already been solved, do nothing
        if (!CPH.GetGlobalVar<bool>("mathsActive")) {
            return true;
        }
        int x = CPH.GetGlobalVar<int>("mathsX");
        // post answer
        CPH.SendMessage($"Nobody solved the equation. X = {x}.");
        // update slobs
        CPH.SlobsSetGdiText(CPH.GetGlobalVar<string>("betweenSceneName"), CPH.GetGlobalVar<string>("slobsTextSourceName"), $"{x}");
        CPH.Wait(5000);
        CPH.SlobsSetGdiText(CPH.GetGlobalVar<string>("betweenSceneName"), CPH.GetGlobalVar<string>("slobsTextSourceName"), "");
        // reset var
        CPH.SetGlobalVar("mathsActive", false);
		return true;
	}
}
