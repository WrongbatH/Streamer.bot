using System;

public class CPHInline
{
	public bool Execute()
	{
		// is game enabled?
        if (!CPH.GetGlobalVar<bool>("wordsActive")){
            return true;
        }
        // send message
        string sw = CPH.GetGlobalVar<string>("selectedWord");
        CPH.SendMessage($"Nobody managed to unscramble the word! The word was '{sw}'");
        // update slobs
        CPH.SlobsSetGdiText(CPH.GetGlobalVar<string>("betweenSceneName"), CPH.GetGlobalVar<string>("slobsTextSourceName"), $"{sw}");
        CPH.Wait(5000);
        CPH.SlobsSetGdiText(CPH.GetGlobalVar<string>("betweenSceneName"), CPH.GetGlobalVar<string>("slobsTextSourceName"), "");
        // end it
        CPH.SetGlobalVar("wordsActive", false);
        return true;
	}
}
