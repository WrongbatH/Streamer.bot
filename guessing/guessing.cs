using System;
using System.IO;
using System.Net.Http;

public class CPHInline
{
	public bool Execute()
	{
        // words/maths already active
        if (CPH.GetGlobalVar<bool>("guessActive")){
            CPH.LogError("Words: words/maths already active");
            return true;
        }

        // set active
        CPH.SetGlobalVar("guessActive", true);

        // set the bounty
        Random rand = new Random();
        int newBounty = CPH.GetGlobalVar<int>("bountyAmount") + rand.Next(2,6);
        // limit of 30 bb
        if (newBounty > 30) {
            newBounty = 30;
        }

        // decide on MOS or WOS
        int switchCase = rand.Next(3);
        CPH.SendMessage($"{switchCase}");

        switch (switchCase){
            case 0:
                Maths(newBounty);
                break;
            case 1:
                Words(newBounty);
                break;
            case 2:
                Pokemon(newBounty);
                break;
        }
        CPH.EnableTimer("guessEnd");
        return true;
	}

    public bool Maths(int newBounty) {
        Random rand = new Random();
        int guessAnswer = rand.Next(1,10);
        // make the formula
        int a = rand.Next(1,10);
        int b = rand.Next(-10,10);
        int c = (guessAnswer*a) + b;
        string guessQuestion = $"{a}x {(b >= 0 ? '+' : null)} {b} = {c}";
        // make the chat message
        string chatMessage = $"Type the value for x in {guessQuestion} for [+{newBounty}]bbs!";
        // output & set values
        SetResults(guessQuestion, $"{guessAnswer}", newBounty, chatMessage);
        return true;
    }
    public bool Words(int newBounty) {
        string guessAnswer = args.ContainsKey("randomWord") && args["randomWord"] != null ? args["randomWord"].ToString() : string.Empty;
        if (String.IsNullOrEmpty(guessAnswer)) {
            // randomWord not supplied
            CPH.LogError("Random word not supplied error");
            CPH.SendMessage($"Error with random word generation");
            return true;
        }
        guessAnswer = guessAnswer.Split('"')[1];
        // scramble
        // turn the selected word into a char[]
        char[] guessAnswerArray = guessAnswer.ToCharArray();
        // mix up the values until they don't match the original
        // (this is to prevent words like "more" gettig scrambled to be "more". It should always result in a scramble.)
        while (guessAnswer == new string(guessAnswerArray)) {
            Shuffle(guessAnswerArray);
        }
        // turn the shuffled char[] into a string
        string guessQuestion = new String(guessAnswerArray);
        string chatMessage = $"Unscramble '{guessQuestion}' for [+{newBounty}]bbs!";
        SetResults(guessQuestion, guessAnswer, newBounty, chatMessage);
        return true;
    }
    
    public bool Pokemon(int newBounty) {
        string path = @$"C:\Users\josep\Desktop\code\streamerbot\pokemon\pokemon.jpg";

		// get random pokemon
        if (!CPH.TryGetArg<string>("pokemon", out string pokemon)) {
            CPH.LogInfo("Unable to get pokemon");
            CPH.SendMessage("Get pokemon failed (1)");
            return false;
        }
        pokemon = pokemon.ToLower();
        
        // change image to that
        using(HttpClient client = new HttpClient()){
            string URL = $"https://img.pokemondb.net/artwork/{pokemon}.jpg";
            
            HttpResponseMessage response = client.GetAsync(URL).GetAwaiter().GetResult();
			
            if (response.IsSuccessStatusCode) {
                byte[] bytes = response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();

                File.WriteAllBytes(path, bytes);
            }
        }

        SetResults(
            "",
            $"{pokemon}",
            newBounty,
            $"Guess the pokemon for [+{newBounty}]bbs!"
        );
        return true;
    }
    

    public bool SetResults (
        string guessQuestion,
        string guessAnswer,
        int bountyAmount,
        string chatMessage
    ){
        // update vars
        CPH.SetGlobalVar("guessQuestion", $"{guessQuestion}");
        CPH.SetGlobalVar("guessAnswer", $"{guessAnswer}");
        CPH.SetGlobalVar("bountyAmount", $"{bountyAmount}");
        // send chat message
        CPH.SendMessage(chatMessage);
        // update message in slobs
        CPH.SlobsSetGdiText(CPH.GetGlobalVar<string>("betweenSceneName"), CPH.GetGlobalVar<string>("slobsTextSourceName"), $"{guessQuestion}");
        CPH.SlobsSetGdiText(CPH.GetGlobalVar<string>("gameSceneName"), CPH.GetGlobalVar<string>("slobsTextSourceName"), $"{guessQuestion}");
        return true;
    }

    public char[] Shuffle (char[] array)
    {
        Random rand = new Random();
        int n = array.Length;
        while (n > 1) 
        {
            int k = rand.Next(n--);
            char temp = array[n];
            array[n] = array[k];
            array[k] = temp;
        }
        return array;
    }
}
