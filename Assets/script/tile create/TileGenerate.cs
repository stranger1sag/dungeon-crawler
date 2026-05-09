using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
public class TileGenerate
{
    public TileBase[] tileBases;
    public int zoom;
    public int mapSize;
    public Dictionary<Vector2Int, Space> map = new();
    public TileGenerate(TileBase[] tileBases = null, int zoom = 20, int mapSize = 9)
    {
        this.tileBases = tileBases;
        this.zoom = zoom;
        this.mapSize = mapSize;
    }
    private void RoomGenerate(int x, int y)
    {
        int width = Random.Range(14, 20);
        int height = Random.Range(14, 20);
        Room room = new Room(new RectInt(new Vector2Int(x * zoom - width / 2, y * zoom - height / 2), new Vector2Int(width, height)));
        room.gridPosition = new Vector2Int(x, y);
        map[new Vector2Int(x, y)] = room;
    }
    private void CorridorGenerate(Room room1, Room room2)
    {
        Vector2Int pos1 = room1.rect.min;
        Vector2Int pos2 = room2.rect.min;
        //生成走廊
        Vector2Int center1 = room1.centerposition;
        Vector2Int center2 = room2.centerposition;
        //判断走廊是水平还是垂直
        bool isVertical = Mathf.Abs(center1.x - center2.x) == 0;

        if (isVertical)
        {
            if (room1.rect.y > room2.rect.y)
            {
                room1.doors.Add(new Vector2Int(center1.x, pos1.y));
                room1.doors.Add(new Vector2Int(center1.x - 1, pos1.y));
                room2.doors.Add(new Vector2Int(center2.x, pos2.y + room2.size.y - 1));
                room2.doors.Add(new Vector2Int(center2.x - 1, pos2.y + room2.size.y - 1));
            }else
            {
                room1.doors.Add(new Vector2Int(center1.x, pos1.y + room1.size.y - 1));
                room1.doors.Add(new Vector2Int(center1.x - 1, pos1.y + room1.size.y - 1));
                room2.doors.Add(new Vector2Int(center2.x, pos2.y));
                room2.doors.Add(new Vector2Int(center2.x - 1, pos2.y));
            }
        }
        else
        {
            if (room1.rect.x > room2.rect.x)
            {
                room1.doors.Add(new Vector2Int(pos1.x, center1.y));
                room1.doors.Add(new Vector2Int(pos1.x, center1.y - 1));
                room2.doors.Add(new Vector2Int(pos2.x + room2.size.x - 1, center2.y));
                room2.doors.Add(new Vector2Int(pos2.x + room2.size.x - 1, center2.y - 1));
            }
            else
            {
                room1.doors.Add(new Vector2Int(pos1.x + room1.size.x - 1, center1.y));
                room1.doors.Add(new Vector2Int(pos1.x + room1.size.x - 1, center1.y - 1));
                room2.doors.Add(new Vector2Int(pos2.x, center2.y));
                room2.doors.Add(new Vector2Int(pos2.x, center2.y - 1));
            }
        }
        var door1 = room1.doors.Last();
        var door2 = room2.doors.Last();
        var corridorRect = new RectInt(
            Mathf.Min(door1.x, door2.x), Mathf.Min(door1.y, door2.y),
            Mathf.Max(2, Mathf.Abs(door1.x - door2.x)), Mathf.Max(2, Mathf.Abs(door1.y - door2.y))
        );
        map[new Vector2Int((center1.x + center2.x) / zoom / 2, (center1.y + center2.y) / zoom / 2)] =new Corridor(corridorRect);
        if (!room1.neighbors.Contains(room2.gridPosition))
            room1.neighbors.Add(room2.gridPosition);
        if (!room2.neighbors.Contains(room1.gridPosition))
            room2.neighbors.Add(room1.gridPosition);
    }
    public Dictionary<Vector2Int, Space> Mapgenerate(int roomCount)
    {
        //从中间扩散生成其他位置的房间
        Queue<(int, int)> queue = new();
        queue.Enqueue((0, 0));
        while (roomCount>0)
        {
            int x, y;
            if (queue.Count == 0)
            {
                do{
                //随机选择一个已经存在的房间继续衍生
                var existingRooms = map.Keys.ToList();
                var randomRoom = existingRooms[Random.Range(0, existingRooms.Count)];
                (x, y) = (randomRoom.x, randomRoom.y);
                }while(map[new Vector2Int(x, y)] is not Room);
            }
            else
            {
                (x, y) = queue.Dequeue();
                if (!map.ContainsKey(new Vector2Int(x, y)))
                {
                    RoomGenerate(x, y);
                    roomCount--;
                    if (roomCount <= 0)
                    {
                        break;
                    }
                }
            }
            
            //四个方向
            for (int i = 0; i < 4; i++)
            {
                // 0: 左, 1: 右, 2: 上, 3: 下
                int newX = x + (i == 0 ? -2 : (i == 1 ? 2 : 0));
                int newY = y + (i == 2 ? -2 : (i == 3 ? 2 : 0));
                if (newX < -5 || newX >= 5 || newY < -5 || newY >= 5)
                {
                    continue;
                }

                if(!map.ContainsKey(new Vector2Int(newX, newY)))
                {
                    if(Random.Range(0f, 1f) > 0.5f)
                    {
                        RoomGenerate(newX, newY);

                        if (map[new Vector2Int(x, y)] is Room room1 && map[new Vector2Int(newX, newY)] is Room room2)
                        {
                            CorridorGenerate(room1, room2);
                        }
                        else
                        {
                            Debug.Log("Error: " + map[new Vector2Int(newX, newY)].GetType());
                        }
                        //将两个房间相连处设置为门
                        queue.Enqueue((newX, newY));
                        roomCount--;
                        if (roomCount <= 0)
                        {
                            break;
                        }
                    }
                }
                else{
                    if(map[new Vector2Int(newX, newY)] is Room room && !map.ContainsKey(new Vector2Int((x + newX) / 2, (y + newY) / 2)))
                    {
                        if(Random.Range(0f, 1f) < 0.3f)
                        {
                            CorridorGenerate((Room)map[new Vector2Int(x, y)], room);
                        }
                    }
                }
            }
        }
        AssignRoomTypes();
        return map;
    }
    private void AssignRoomTypes()
    {
        var rooms = map.Values.OfType<Room>().ToList();
        if (rooms.Count == 0) return;

        Room startRoom = map[Vector2Int.zero] as Room;
        if (startRoom == null) return;

        // BFS 从起点计算每个房间的距离
        Dictionary<Vector2Int, int> distance = new();
        Queue<Room> queue = new();
        queue.Enqueue(startRoom);
        distance[startRoom.gridPosition] = 0;
        while (queue.Count > 0)
        {
            Room current = queue.Dequeue();
            foreach (Vector2Int neighborPos in current.neighbors)
            {
                if (!distance.ContainsKey(neighborPos) && map[neighborPos] is Room neighbor)
                {
                    distance[neighborPos] = distance[current.gridPosition] + 1;
                    queue.Enqueue(neighbor);
                }
            }
        }

        startRoom.roomType = RoomType.Normal;

        if (rooms.Count < 5)
        {
            // 小地图：最远的做 Boss，其余 Normal
            Room furthest = rooms.OrderByDescending(r => distance.GetValueOrDefault(r.gridPosition, 0)).First();
            furthest.roomType = RoomType.Boss;
            return;
        }

        int maxDist = distance.Values.Max();

        // Tier 1: Boss — BFS 最远的房间
        Room bossRoom = rooms.Where(r => distance.ContainsKey(r.gridPosition) && distance[r.gridPosition] == maxDist)
            .OrderBy(_ => Random.value).First();
        bossRoom.roomType = RoomType.Boss;

        // Tier 2: 死胡同房间（排除起点和 Boss）
        var deadEnds = rooms.Where(r => r.neighbors.Count <= 1 && r != startRoom && r != bossRoom)
            .OrderBy(_ => Random.value).ToList();

        // Tier 3: 宝箱房间从死胡同中选 1-2 个
        int treasureCount = Mathf.Min(deadEnds.Count, Random.Range(1, 3));
        for (int i = 0; i < treasureCount; i++)
            deadEnds[i].roomType = RoomType.Treasure;

        // Tier 4: 事件房间从中等距离房间中选 2-3 个
        var eventCandidates = rooms.Where(r => r.roomType == RoomType.Normal && r != startRoom && r != bossRoom)
            .OrderBy(_ => Random.value).ToList();
        int eventCount = Mathf.Min(eventCandidates.Count, Random.Range(2, 4));
        for (int i = 0; i < eventCount; i++)
            eventCandidates[i].roomType = RoomType.Event;

        // Tier 5: 精英房间从中等距离中选 2-3 个
        var eliteCandidates = rooms.Where(r => r.roomType == RoomType.Normal && r != startRoom)
            .OrderBy(r => r == bossRoom ? int.MaxValue : Mathf.Abs(distance.GetValueOrDefault(r.gridPosition, 0) - maxDist / 2))
            .ToList();
        int eliteCount = Mathf.Min(eliteCandidates.Count, Random.Range(2, 4));
        for (int i = 0; i < eliteCount; i++)
            eliteCandidates[i].roomType = RoomType.Elite;
    }
}