using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public enum RoomType
{
    Normal,
    Boss,
    Treasure,
    Shop
}
public class Room : Space
{
    //房间系统
    public RoomType roomType;
    public Tilemap roomTilemap;
    public Vector2Int size;
    public Vector2Int centerposition;
    public List<Vector2Int> doors = new();
    public RectInt rect;
    public Room(RectInt rect)
    {
        this.size = new Vector2Int(rect.width, rect.height);
        this.centerposition = new Vector2Int(rect.x + rect.width / 2, rect.y + rect.height / 2);
        this.rect = rect;
    }
    public bool IsDoor(Vector2Int position)
    {
        return doors.Contains(position);
    }
}
