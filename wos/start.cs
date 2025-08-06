using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;

public class CPHInline
{
    private Random rng = new Random();
	public bool Execute()
	{
        while (CPH.GetGlobalVar<bool>("wordsActive") || CPH.GetGlobalVar<bool>("mathsActive")){
            // words/maths already active
            CPH.LogError("Words: words/maths already active");
            CPH.Wait(10000);
        }
        
        // set active
        CPH.SetGlobalVar("wordsActive", true);
		// pick a word
        string selectedWord = args.ContainsKey("randomWord") && args["randomWord"] != null ? args["randomWord"].ToString() : string.Empty;
        CPH.LogInfo(selectedWord);
        if (String.IsNullOrEmpty(selectedWord)) {
            // randomWord not supplied
            CPH.LogError("Random word not supplied error");
		    CPH.SendMessage($"Error with randomWord");
            return true;
        }
        selectedWord = selectedWord.Split('"')[1];
        // jumble the letters
        char[] selectedWordArray = selectedWord.ToCharArray();
        while (selectedWord == new string(selectedWordArray)) {
             Shuffle(selectedWordArray);
        }
        // turn it back into a string
        string shuffledWord = new String(selectedWordArray);
        // add both values to global
        CPH.SetGlobalVar("shuffledWord", $"{shuffledWord}");
        CPH.SetGlobalVar("selectedWord", $"{selectedWord}");
        // set the bounty
        int newBounty = CPH.GetGlobalVar<int>("bountyAmount") + rng.Next(2,6);
        // limit of 30 bb
        if (newBounty > 30) {
            newBounty = 30;
        }
        CPH.SetGlobalVar("bountyAmount", newBounty);
        // update SLOBS to show scrambled word
        CPH.SendMessage($"Unscramble this word '{shuffledWord.ToUpper()}' for [+{newBounty}] batbucks!");
        CPH.SlobsSetGdiText(CPH.GetGlobalVar<string>("betweenSceneName"), CPH.GetGlobalVar<string>("slobsTextSourceName"), $"{shuffledWord.ToUpper()}");
        CPH.SlobsSetGdiText(CPH.GetGlobalVar<string>("gameSceneName"), CPH.GetGlobalVar<string>("slobsTextSourceName"), $"{shuffledWord.ToUpper()}");

		return true;
	}
    public char[] Shuffle (char[] array)
    {
        int n = array.Length;
        while (n > 1) 
        {
            int k = rng.Next(n--);
            char temp = array[n];
            array[n] = array[k];
            array[k] = temp;
        }
        return array;
    }

    public string[] Words = {"hello", "world", "anything"};
}
