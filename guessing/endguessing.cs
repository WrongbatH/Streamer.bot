using System;
using System.IO;

public class CPHInline
{
	public bool Execute()
	{
        // if already been solved, do nothing
        if (!CPH.GetGlobalVar<bool>("guessActive")) {
            return true;
        }
        // reset var
        CPH.SetGlobalVar("guessActive", false);
        
        string guessAnswer = CPH.GetGlobalVar<string>("guessAnswer");
        // post answer
        CPH.SendMessage($"Time's up! The answer was {guessAnswer}.");
        // update slobs & delete pokemon image if exists
        CPH.SlobsSetGdiText(CPH.GetGlobalVar<string>("betweenSceneName"), CPH.GetGlobalVar<string>("slobsTextSourceName"), $"{guessAnswer}");
        if (File.Exists(@$"C:\Users\josep\Desktop\code\streamerbot\pokemon\pokemon.jpg")){
            File.Delete(@$"C:\Users\josep\Desktop\code\streamerbot\pokemon\pokemon.jpg");
        }
        CPH.Wait(5000);
        CPH.SlobsSetGdiText(CPH.GetGlobalVar<string>("betweenSceneName"), CPH.GetGlobalVar<string>("slobsTextSourceName"), "");
		return true;
	}
}
