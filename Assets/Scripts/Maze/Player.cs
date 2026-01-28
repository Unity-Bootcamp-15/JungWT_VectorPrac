using System;
using System.Collections.Generic;
using UnityEngine;

class Pos
{
    public Pos(int y, int x) { Y = y; X = x; }

    public int Y;
    public int X;
}

struct PQNode : IComparable<PQNode>
{
    public int F;
    public int G;
    public int Y;
    public int X;
    public int CompareTo(PQNode other)
    {
        if (F == other.F)
            return 0;
        return F < other.F ? 1 : -1;
    }
}

public class Player : MonoBehaviour
{
    public int PosY { get; private set; }
    public int PosX { get; private set; }

    private Board _board;

    private bool _isBoardCreated = false;

    private List<Pos> _points = new List<Pos>(); // list of move to positions
    private List<Pos> _exploredAstar = new List<Pos>(); // A* 탐색 위치
    private List<Pos> _exploredBFS = new List<Pos>(); // BFS 탐색 위치
    private GameObject _visualContainer; // 시각화 오브젝트들의 부모

    public void Initialize(int posY, int posX, int DestY, int DestX, Board board)
    {
        _points.Clear();
        _exploredAstar.Clear();
        _exploredBFS.Clear();
        _isBoardCreated = true;

        PosY = posY;
        PosX = posX;
        _board = board;

        transform.position = new Vector3(PosX, 0, -PosY);

        Astar();
        BFS();
        VisualizeAllPoints();
    }

    void VisualizeAllPoints()
    {
        // 기존 컨테이너가 있으면 삭제
        if (_visualContainer != null)
            Destroy(_visualContainer);

        // 새 빈 오브젝트 생성
        _visualContainer = new GameObject("VisualContainer");

        // A* 탐색 위치를 HashSet으로 변환 (빠른 검색용)
        HashSet<(int, int)> astarSet = new HashSet<(int, int)>();
        foreach (Pos p in _exploredAstar)
            astarSet.Add((p.Y, p.X));

        // BFS 탐색 위치를 HashSet으로 변환
        HashSet<(int, int)> bfsSet = new HashSet<(int, int)>();
        foreach (Pos p in _exploredBFS)
            bfsSet.Add((p.Y, p.X));

        // 모든 위치 합집합
        HashSet<(int, int)> allPositions = new HashSet<(int, int)>(astarSet);
        allPositions.UnionWith(bfsSet);

        foreach (var pos in allPositions)
        {
            bool inAstar = astarSet.Contains(pos);
            bool inBFS = bfsSet.Contains(pos);

            Color color;
            if (inAstar && inBFS)
                color = Color.crimson; // crimson (겹치는 부분)
            else if (inAstar)
                color = Color.black; // A* 전용 (빨간색)
            else
                color = Color.paleGoldenRod; // BFS 전용 (lightGray)

            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.SetParent(_visualContainer.transform);
            go.transform.name = "explored";
            go.transform.localScale = new Vector3(1f, 1f, 1f);
            go.transform.position = new Vector3(pos.Item2, 0.3f, -pos.Item1);
            go.GetComponent<MeshRenderer>().material.color = color;
        }
    }

    enum Dir
    {
        Up = 0,
        Left = 1,
        Down = 2,
        Right = 3
    }
    int _dir = (int)Dir.Right;

    void RightHand()
    {
        int[] frontY = new int[] { -1, 0, 1, 0 };
        int[] frontX = new int[] { 0, -1, 0, 1 };

        int[] rightY = new int[] { 0, -1, 0, 1 };
        int[] rightX = new int[] { 1, 0, -1, 0 };

        _points.Add(new Pos(PosY, PosX));

        while (PosY != _board.DestY || PosX != _board.DestX)
        {
            if (_board.Tile[PosY + frontY[_dir], PosX + frontX[_dir]] == TileType.Wall)
            {
                //turn left
                _dir = (_dir + 1) % 4;

                PosY = PosY + frontY[_dir];
                PosX = PosX + frontX[_dir];

                _points.Add(new Pos(PosY, PosX));
            }
            else if (_board.Tile[PosY + frontY[_dir], PosX + frontY[_dir]] != TileType.Wall)
            {

            }
            else
            {

            }
        }
    }
    void BFS()
    {
        int[] deltaY = { -1, 0, 1, 0 };
        int[] deltaX = { 0, -1, 0, 1 };
        bool[,] found = new bool[_board.Size, _board.Size];
        Pos[,] parent = new Pos[_board.Size, _board.Size];

        Queue<Pos> queue = new Queue<Pos>();

        //start position
        queue.Enqueue(new Pos(PosY, PosX)); 
        found[PosY, PosX] = true;
        parent[PosY, PosX] = new Pos(PosY, PosX);

        while (queue.Count > 0)
        {
            Pos pos = queue.Dequeue();

            //current position Y
            int nowY = pos.Y;
            //current position X
            int nowX = pos.X;

            // 탐색한 위치 기록
            _exploredBFS.Add(new Pos(nowY, nowX));

            // 목적지 도달 시 탐색 종료
            if (nowY == _board.DestY && nowX == _board.DestX)
                break;

            //check 4 directions
            for (int i = 0; i < 4; i++)
            {
                int nextY = nowY + deltaY[i];
                int nextX = nowX + deltaX[i];

                //out of bounds check
                if (nextY < 0 || nextX < 0 || nextY >= _board.Size || nextX >= _board.Size) continue;

                //wall check
                if (_board.Tile[nextY, nextX] == TileType.Wall) continue;

                //already found check
                if (found[nextY, nextX]) continue;

                queue.Enqueue(new Pos(nextY, nextX));
                found[nextY, nextX] = true;
                parent[nextY, nextX] = new Pos(nowY, nowX);
                
            }
        }

        //reconstruct path
        int y = _board.DestY;
        int x = _board.DestX;

        while (parent[y, x].Y != y || parent[y, x].X != x)
        {
            _points.Add(new Pos(y, x));
            Pos pos = parent[y, x];
            y = pos.Y;
            x = pos.X;
        }
        _points.Add(new Pos(y, x));
        _points.Reverse();
    }
    void Astar()
    {
        int[] deltaY = { -1, 0, 1, 0 };
        int[] deltaX = { 0, -1, 0, 1 };
        int[] cost = new int[] { 1, 1, 1, 1 };

        bool[,] closed = new bool[_board.Size, _board.Size];
        int[,] open = new int[_board.Size, _board.Size];
        for (int y = 0; y < _board.Size; y++)
            for (int x = 0; x < _board.Size; x++)
                open[y, x] = Int32.MaxValue;

        Pos[,] parent = new Pos[_board.Size, _board.Size];

        PriorityQueue<PQNode> pq = new PriorityQueue<PQNode>();
        open[PosY, PosX] = Math.Abs(_board.DestY - PosY) + Math.Abs(_board.DestX - PosX);
        pq.Push(new PQNode() { F = Math.Abs(_board.DestY - PosY) + Math.Abs(_board.DestX - PosX), G = 0, Y = PosY, X = PosX });
        parent[PosY, PosX] = new Pos(PosY, PosX);

        while (pq.Count > 0)
        {
            PQNode node = pq.Pop();

            if (closed[node.Y, node.X]) continue;

            closed[node.Y, node.X] = true;

            // 탐색한 위치 기록
            _exploredAstar.Add(new Pos(node.Y, node.X));

            // 목적지 도달 시 탐색 종료
            if (node.Y == _board.DestY && node.X == _board.DestX) break;

            for (int i = 0; i < 4; i++)
            {
                int nextY = node.Y + deltaY[i];
                int nextX = node.X + deltaX[i];

                if (nextY < 0 || nextX < 0 || nextY >= _board.Size || nextX >= _board.Size) continue;
                if (_board.Tile[nextY, nextX] == TileType.Wall) continue;
                if (closed[nextY, nextX]) continue;

                int g = node.G + cost[i];
                int h = Math.Abs(_board.DestY - nextY) + Math.Abs(_board.DestX - nextX);

                if (open[nextY, nextX] <= g + h) continue;

                open[nextY, nextX] = g + h;
                pq.Push(new PQNode() { F = g + h, G = g, Y = nextY, X = nextX });
                parent[nextY, nextX] = new Pos(node.Y, node.X);
            }
        }

        //reconstruct path
        int dy = _board.DestY;
        int dx = _board.DestX;

        while (parent[dy, dx].Y != dy || parent[dy, dx].X != dx)
        {
            _points.Add(new Pos(dy, dx));
            Pos pos = parent[dy, dx];
            dy = pos.Y;
            dx = pos.X;
        }
        _points.Add(new Pos(dy, dx));
        _points.Reverse();
    }
    private const float MOVE_TICK = 0.1f;
    private float _sumTick = 0;
    int _lastIndex = 0;

    private void Update()
    {
        /*
        if (_lastIndex >= _points.Count) return;

        if (_isBoardCreated == false) return;

        _sumTick += Time.deltaTime;

        if (_sumTick < MOVE_TICK) return;

        _sumTick = 0;

        PosY = _points[_lastIndex].Y;
        PosX = _points[_lastIndex].X;
        _lastIndex++;
        transform.position = new Vector3(PosX, 0, -PosY);
        */
    }
    /*
    private void Test()
    {
        int dir = Random.Range(0, 5);

        int nextY = PosY; // ���� �÷��̾��� ��ġ
        int nextX = PosX;

        switch (dir)
        {
            case 0:
                nextY = PosY - 1;
                break;
            case 1:
                nextY = PosY + 1;
                break;
            case 2:
                nextX = PosX - 1;
                break;
            case 3:
                nextX = PosX + 1;
                break;
        }

        if (nextY < 0 || nextY >= _board.Size) return;
        if (nextX < 0 || nextX >= _board.Size) return;
        if (_board.Tile[nextY, nextX] == TileType.Wall) return;

        PosY = nextY;
        PosX = nextX;
        transform.position = new Vector3(PosX, 0, -PosY);
    }
    */
}