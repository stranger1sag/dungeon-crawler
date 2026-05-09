using UnityEngine;

public class Corridor : Space
{
    //走廊宽度为两列
    public RectInt rect;
    public Corridor(RectInt rect)
    {
        this.rect = rect;
    }
}