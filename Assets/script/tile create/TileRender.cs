using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileRender : MonoBehaviour
{
    // Start is called before the first frame update
    public Tilemap floortilemap;
    public Tilemap walltilemap;
    public Tilemap holetilemap;
    public int mapSize = 9;
    //每个房间的中心位置坐标乘以zoom就是在tilemap上的坐标
    public int zoom = 20;
    //房间为1，概率生成0.5，随之生成走廊，走廊为2，概率生成提升到0.7、
    public Dictionary<Vector2Int, Space> map = new();
    public Dictionary<Vector2Int,Room> RoomDictionary = new();
    public TileBase leftupcorner;
    public TileBase rightupcorner;
    public TileBase leftdowncorner;
    public TileBase rightdowncorner;
    public TileBase outhole;
    public TileBase[] upwall;
    public TileBase[] downwall;
    public TileBase[] leftwall;
    public TileBase[] rightwall;
    public TileBase[] floor;
    public TileBase rightdowncorridorcorner;
    public TileBase leftdowncorridorcorner; 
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
        //ShowMap();
    }
    //新房间存储
    
    //生成房间
    private void RoomRender(Room newRoom)
    {
        int leftBound = newRoom.rect.x;
        int bottomBound = newRoom.rect.y;
        int rightBound = leftBound + newRoom.rect.width - 1;
        int topBound = bottomBound + newRoom.rect.height - 1;

        for(int x = leftBound; x <= rightBound; x++)
        {
            for(int y = bottomBound; y <= topBound; y++)
            {   
                
                bool isLeftEdge = x == leftBound;
                bool isRightEdge = x == rightBound;
                bool isBottomEdge = y == bottomBound;
                bool isTopEdge = y == topBound;
                if (newRoom.IsDoor(new Vector2Int(x, y)))
                {
                    floortilemap.SetTile(new Vector3Int(x, y, 0), floor[Random.Range(0, floor.Length)]);
                }
                //地板（最常见的情况）
                else if (!isLeftEdge && !isRightEdge && !isBottomEdge && !isTopEdge)
                {
                    floortilemap.SetTile(new Vector3Int(x, y, 0), floor[Random.Range(0, floor.Length)]);
                }
                //左上角
                else if (isLeftEdge && isTopEdge)
                {
                    walltilemap.SetTile(new Vector3Int(x, y, 0), leftupcorner);
                }
                //右上角
                else if(isRightEdge && isTopEdge)
                {
                    walltilemap.SetTile(new Vector3Int(x, y, 0), rightupcorner);
                }
                //左下角
                else if(isLeftEdge && isBottomEdge)
                {
                    walltilemap.SetTile(new Vector3Int(x, y, 0), leftdowncorner);
                }
                //右下角
                else if(isRightEdge && isBottomEdge)
                {
                    walltilemap.SetTile(new Vector3Int(x, y, 0), rightdowncorner);
                }
                //左墙
                else if(isLeftEdge)
                {
                    walltilemap.SetTile(new Vector3Int(x, y, 0), leftwall[Random.Range(0, leftwall.Length)]);
                }
                //右墙
                else if(isRightEdge)
                {
                    walltilemap.SetTile(new Vector3Int(x, y, 0), rightwall[Random.Range(0, rightwall.Length)]);
                }
                //下墙
                else if(isBottomEdge)
                {
                    walltilemap.SetTile(new Vector3Int(x, y, 0), downwall[Random.Range(0, downwall.Length)]);
                }
                //上墙
                else if(isTopEdge)
                {
                    walltilemap.SetTile(new Vector3Int(x, y, 0), upwall[Random.Range(0, upwall.Length)]);
                }
                
                //上墙
                if(newRoom.IsDoor(new Vector2Int(x, y - 1)) && !newRoom.IsDoor(new Vector2Int(x, y)) && (isRightEdge || isLeftEdge))
                {
                    walltilemap.SetTile(new Vector3Int(x, y, 0), upwall[Random.Range(0, upwall.Length)]);
                }
                //左下角墙
                else if((newRoom.IsDoor(new Vector2Int(x + 1, y)) && !newRoom.IsDoor(new Vector2Int(x, y)) && isBottomEdge)
                ||(newRoom.IsDoor(new Vector2Int(x, y + 1)) && !newRoom.IsDoor(new Vector2Int(x , y)) && isLeftEdge))
                {
                    walltilemap.SetTile(new Vector3Int(x, y, 0), leftdowncorridorcorner);
                }
                //右下角墙
                else if((newRoom.IsDoor(new Vector2Int(x - 1, y)) && !newRoom.IsDoor(new Vector2Int(x, y)) && isBottomEdge)
                ||(newRoom.IsDoor(new Vector2Int(x, y + 1)) && !newRoom.IsDoor(new Vector2Int(x , y)) && isRightEdge))
                {
                    walltilemap.SetTile(new Vector3Int(x, y, 0), rightdowncorridorcorner);
                }
                
                
            }   
        }
    }
    private void CorridorRender(Corridor corridor)
    {
        // 改进判断逻辑：宽度大于高度则为水平走廊，否则为垂直走廊
        bool isVertical = corridor.rect.height > corridor.rect.width;
        
        for(int x = corridor.rect.x + (isVertical ? 0 : 1); x < corridor.rect.x + corridor.rect.width; x++)
        {
            for(int y = corridor.rect.y + (isVertical ? 1 : 0); y < corridor.rect.y + corridor.rect.height; y++)
            {
                floortilemap.SetTile(new Vector3Int(x, y, 0), floor[Random.Range(0, floor.Length)]);
                
                if (isVertical)
                {
                    if (x == corridor.rect.x)
                        walltilemap.SetTile(new Vector3Int(x-1, y, 0), leftwall[Random.Range(0, leftwall.Length)]);
                    else if (x == corridor.rect.x + corridor.rect.width - 1)
                        walltilemap.SetTile(new Vector3Int(x+1, y, 0), rightwall[Random.Range(0, rightwall.Length)]);
                }
                else
                {
                    if (y == corridor.rect.y)
                        walltilemap.SetTile(new Vector3Int(x, y-1, 0), downwall[Random.Range(0, downwall.Length)]);
                    else if (y == corridor.rect.y + corridor.rect.height - 1)
                        walltilemap.SetTile(new Vector3Int(x, y+1, 0), upwall[Random.Range(0, upwall.Length)]);
                }
            }
        }
    }

    
    public void Render()
    {
        for(int i = -5; i <= 5; i++)
        {
            for(int j = -5; j <= 5; j++)
            {      
                if (map.ContainsKey(new Vector2Int(i, j)))
                {
                    if (map[new Vector2Int(i, j)] is Room room)
                    {
                        RoomRender(room);
                    }
                    else if (map[new Vector2Int(i, j)] is Corridor corridor)
                    {
                        CorridorRender(corridor);
                    }
                }
            }
        }

        for (int i = -5*zoom; i <= 5*zoom; i++)
        {
            for (int j = -5*zoom; j <= 5*zoom; j++)
            {
                holetilemap.SetTile(new Vector3Int(i, j, 0), outhole);
            }
        }
    }
}

