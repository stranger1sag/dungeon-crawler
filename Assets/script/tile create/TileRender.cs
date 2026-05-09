using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileRender : MonoBehaviour
{
    public Tilemap floortilemap;
    public Tilemap walltilemap;
    public Tilemap holetilemap;
    public int mapSize = 9;
    public int zoom = 20;
    public Dictionary<Vector2Int, Space> map = new();
    public Dictionary<Vector2Int, Room> RoomDictionary = new();
    public TileBase outhole;
    public TileBase[] corridorFloor;
    public TileBase rightdowncorridorcorner;
    public TileBase leftdowncorridorcorner;
    public RoomTileConfig[] roomTileConfigs;
    private readonly int roomcount = 15;
    private TileGenerate tileGenerate;

    void Awake()
    {
        tileGenerate = new TileGenerate(null, zoom, mapSize);
    }
    void Start()
    {
        map = tileGenerate.Mapgenerate(roomcount);
        Render();
    }

    private RoomTileConfig GetConfig(RoomType type)
    {
        int index = (int)type;
        if (roomTileConfigs != null && index >= 0 && index < roomTileConfigs.Length && roomTileConfigs[index] != null)
            return roomTileConfigs[index];
        // fallback 到 Normal
        return roomTileConfigs?[(int)RoomType.Normal];
    }

    private void RoomRender(Room newRoom)
    {
        int leftBound = newRoom.rect.x;
        int bottomBound = newRoom.rect.y;
        int rightBound = leftBound + newRoom.rect.width - 1;
        int topBound = bottomBound + newRoom.rect.height - 1;

        RoomTileConfig config = GetConfig(newRoom.roomType);
        TileBase[] currentFloorSet = config != null ? config.floorTiles : corridorFloor;

        for (int x = leftBound; x <= rightBound; x++)
        {
            for (int y = bottomBound; y <= topBound; y++)
            {
                bool isLeftEdge = x == leftBound;
                bool isRightEdge = x == rightBound;
                bool isBottomEdge = y == bottomBound;
                bool isTopEdge = y == topBound;

                if (newRoom.IsDoor(new Vector2Int(x, y)))
                {
                    floortilemap.SetTile(new Vector3Int(x, y, 0), currentFloorSet[Random.Range(0, currentFloorSet.Length)]);
                }
                else if (!isLeftEdge && !isRightEdge && !isBottomEdge && !isTopEdge)
                {
                    floortilemap.SetTile(new Vector3Int(x, y, 0), currentFloorSet[Random.Range(0, currentFloorSet.Length)]);
                }
                else if (isLeftEdge && isTopEdge)
                    walltilemap.SetTile(new Vector3Int(x, y, 0), config.leftUpCorner);
                else if (isRightEdge && isTopEdge)
                    walltilemap.SetTile(new Vector3Int(x, y, 0), config.rightUpCorner);
                else if (isLeftEdge && isBottomEdge)
                    walltilemap.SetTile(new Vector3Int(x, y, 0), config.leftDownCorner);
                else if (isRightEdge && isBottomEdge)
                    walltilemap.SetTile(new Vector3Int(x, y, 0), config.rightDownCorner);
                else if (isLeftEdge)
                    walltilemap.SetTile(new Vector3Int(x, y, 0), config.leftWall[Random.Range(0, config.leftWall.Length)]);
                else if (isRightEdge)
                    walltilemap.SetTile(new Vector3Int(x, y, 0), config.rightWall[Random.Range(0, config.rightWall.Length)]);
                else if (isBottomEdge)
                    walltilemap.SetTile(new Vector3Int(x, y, 0), config.downWall[Random.Range(0, config.downWall.Length)]);
                else if (isTopEdge)
                    walltilemap.SetTile(new Vector3Int(x, y, 0), config.upWall[Random.Range(0, config.upWall.Length)]);

                if (newRoom.IsDoor(new Vector2Int(x, y - 1)) && !newRoom.IsDoor(new Vector2Int(x, y)) && (isRightEdge || isLeftEdge))
                    walltilemap.SetTile(new Vector3Int(x, y, 0), config.upWall[Random.Range(0, config.upWall.Length)]);
                else if ((newRoom.IsDoor(new Vector2Int(x + 1, y)) && !newRoom.IsDoor(new Vector2Int(x, y)) && isBottomEdge)
                      || (newRoom.IsDoor(new Vector2Int(x, y + 1)) && !newRoom.IsDoor(new Vector2Int(x, y)) && isLeftEdge))
                    walltilemap.SetTile(new Vector3Int(x, y, 0), leftdowncorridorcorner);
                else if ((newRoom.IsDoor(new Vector2Int(x - 1, y)) && !newRoom.IsDoor(new Vector2Int(x, y)) && isBottomEdge)
                      || (newRoom.IsDoor(new Vector2Int(x, y + 1)) && !newRoom.IsDoor(new Vector2Int(x, y)) && isRightEdge))
                    walltilemap.SetTile(new Vector3Int(x, y, 0), rightdowncorridorcorner);
            }
        }
    }

    private void CorridorRender(Corridor corridor)
    {
        bool isVertical = corridor.rect.height > corridor.rect.width;
        RoomTileConfig config = GetConfig(RoomType.Normal);
        TileBase[] corridorWallsLeft = config != null ? config.leftWall : null;
        TileBase[] corridorWallsRight = config != null ? config.rightWall : null;
        TileBase[] corridorWallsDown = config != null ? config.downWall : null;
        TileBase[] corridorWallsUp = config != null ? config.upWall : null;

        for (int x = corridor.rect.x + (isVertical ? 0 : 1); x < corridor.rect.x + corridor.rect.width; x++)
        {
            for (int y = corridor.rect.y + (isVertical ? 1 : 0); y < corridor.rect.y + corridor.rect.height; y++)
            {
                floortilemap.SetTile(new Vector3Int(x, y, 0), corridorFloor[Random.Range(0, corridorFloor.Length)]);

                if (isVertical)
                {
                    if (x == corridor.rect.x && corridorWallsLeft != null)
                        walltilemap.SetTile(new Vector3Int(x - 1, y, 0), corridorWallsLeft[Random.Range(0, corridorWallsLeft.Length)]);
                    else if (x == corridor.rect.x + corridor.rect.width - 1 && corridorWallsRight != null)
                        walltilemap.SetTile(new Vector3Int(x + 1, y, 0), corridorWallsRight[Random.Range(0, corridorWallsRight.Length)]);
                }
                else
                {
                    if (y == corridor.rect.y && corridorWallsDown != null)
                        walltilemap.SetTile(new Vector3Int(x, y - 1, 0), corridorWallsDown[Random.Range(0, corridorWallsDown.Length)]);
                    else if (y == corridor.rect.y + corridor.rect.height - 1 && corridorWallsUp != null)
                        walltilemap.SetTile(new Vector3Int(x, y + 1, 0), corridorWallsUp[Random.Range(0, corridorWallsUp.Length)]);
                }
            }
        }
    }

    public void Render()
    {
        RoomDictionary.Clear();
        for (int i = -5; i <= 5; i++)
        {
            for (int j = -5; j <= 5; j++)
            {
                if (map.TryGetValue(new Vector2Int(i, j), out Space space) && space is Room room)
                {
                    RoomDictionary[room.gridPosition] = room;
                    RoomRender(room);
                }
                else if (map.TryGetValue(new Vector2Int(i, j), out Space corridorSpace) && corridorSpace is Corridor corridor)
                {
                    CorridorRender(corridor);
                }
            }
        }

        for (int i = -5 * zoom; i <= 5 * zoom; i++)
        {
            for (int j = -5 * zoom; j <= 5 * zoom; j++)
            {
                holetilemap.SetTile(new Vector3Int(i, j, 0), outhole);
            }
        }
    }
}
