using System;

public enum HomeItemEffect
{
    None,
    ReduceHunger,
    ReduceSick,
    ReduceMutation,
    ImproveMood
}

[Serializable]
public class HomeItem
{
    public string id;
    public string displayName;
    public int amount = 1;
    public HomeItemEffect effect;
    public int value = 20;
}
