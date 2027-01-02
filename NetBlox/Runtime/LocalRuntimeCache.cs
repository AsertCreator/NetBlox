using MoonSharp.Interpreter;

namespace NetBlox.Runtime;

public class LocalRuntimeCache
{
    public GameManager GameManager => isReasonWhy;

    private Dictionary<(string, object), WeakReference<UserData>> thePainItself = [];
    private GameManager isReasonWhy;

    // apparently lua and by extension moonsharp don't let you neatly hash userdata's.
    // so your only way to make userdata's suitable as table keys is to turn them into
    // unique references. this is good if you think about it. saves memory and stuff i dunno.

    public LocalRuntimeCache(GameManager gameManager)
    {
        isReasonWhy = gameManager;
    }

    public UserData? RetrieveFromCache(string tag, object value)
    {
        thePainItself.TryGetValue((tag, value), out WeakReference<UserData>? userData);
        if (userData == null)
            return null;
        if (!userData.TryGetTarget(out UserData? returnValue))
        {
            thePainItself.Remove((tag, value));
            return null;
        }
        return returnValue;
    }
    public void PutToCache(string tag, object value, UserData userData)
    {
        thePainItself[(tag, value)] = new WeakReference<UserData>(userData);
    }
    public void Update(string tag, UserData data, object oldValue, object newValue)
    {
        if (thePainItself.TryGetValue((tag, newValue), out WeakReference<UserData>? userDataRef))
            userDataRef.SetTarget(data);
        else
            thePainItself[(tag, newValue)] = new WeakReference<UserData>(data);
    }
}