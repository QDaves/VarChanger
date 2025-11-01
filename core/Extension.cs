using Xabbo.GEarth;

namespace VarChanger.Core;

public class Extension : GEarthExtension
{
    public ProxyManager? proxy { get; private set; }
    private readonly Dictionary<string, string> gamedata = new();

    public Extension() : base(new GEarthOptions
    {
        Name = "VarChanger",
        Description = "Override gamedata files",
        Author = "QDave",
        Version = "1.0.0",
        ShowDeleteButton = true,
        ShowLeaveButton = true
    })
    {
        proxy = new ProxyManager(gamedata);
        proxy.start();
    }

    public void setgamedata(string name, string filepath)
    {
        gamedata[name] = filepath;
    }

    public void removegamedata(string name)
    {
        gamedata.Remove(name);
    }

    public void setmode(bool unity)
    {
        if (proxy != null)
            proxy.isunity = unity;
    }
}
