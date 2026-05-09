using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "Dungeon/Room Tile Config")]
public class RoomTileConfig : ScriptableObject
{
    public TileBase[] floorTiles;
    public TileBase leftUpCorner;
    public TileBase rightUpCorner;
    public TileBase leftDownCorner;
    public TileBase rightDownCorner;
    public TileBase[] upWall;
    public TileBase[] downWall;
    public TileBase[] leftWall;
    public TileBase[] rightWall;
}
