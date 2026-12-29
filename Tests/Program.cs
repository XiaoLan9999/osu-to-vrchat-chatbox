using OsuOscVRC.Config;
using OsuOscVRC.Data;
using OsuOscVRC.Formatter;

var config = new AppConfig
{
    Templates = new TemplatesConfig
    {
        PlayingLine1 = "play",
        PlayingLine2 = "mods:{mods}",
        ResultScreen = "result:{mods}"
    }
};

void Check(string input, string hidden, string expected)
{
    config.HiddenMods = hidden;
    var state = new OsuState();
    state.Play.Mods.Name = input;
    var playing = ChatboxFormatter.Format(state, GameState.Playing, config);
    if (playing != $"play\nmods:{expected}")
        throw new Exception($"Play {input} hiding {hidden}: {playing}");

    state.Play.Mods.Name = "NF";
    state.ResultsScreen.Mods.Name = input;
    var result = ChatboxFormatter.Format(state, GameState.ResultScreen, config);
    if (result != $"result:{expected}")
        throw new Exception($"Result {input} hiding {hidden}: {result}");
}

Check("HDZZ", "HD", "ZZ");
Check("HDHRZZ", "Hidden", "HR,ZZ");
Check("HDHRZZ", "HR", "HD,ZZ");
Check("10KHD", "KEY10", "HD");
Check("HDRX", "relax", "HD");
Check("HDZZ", "RX", "HDZZ");
Check("HDZZ", "", "HDZZ");
Check("HD,RX", "hd relax", "");
Check("ZZ", "HD", "ZZ");
Console.WriteLine("Hidden Mods passed in play and results.");
