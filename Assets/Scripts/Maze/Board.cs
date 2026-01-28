using UnityEngine;

public enum TileType
{
    Empty,
    Wall,

}

public class Board : MonoBehaviour
{


    public TileType[,] Tile { get; private set; }
    public int Size   { get; set; }
    
    public int DestY { get; set; }
    public int DestX { get; set; }

    private Transform _maze;
    private Shader _shader;
    private Material emptyMat;
    private Material wallMat;

    public void Start()
    {
        _shader = Shader.Find("Universal Render Pipeline/Lit");
        emptyMat = new Material(_shader);
        emptyMat.color = Color.cornflowerBlue;
        wallMat = new Material(_shader);
        wallMat.color = Color.goldenRod;
    }

    public void Initialize(int size) //Gen Maze Data
    {
        Size = size;
        Tile = new TileType[size, size];

        DestY = Size - 2;
        DestX = Size - 2;

        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                if(x == 0 || y == 0 || x == Size - 1 || y == Size - 1)
                {
                    Tile[y, x] = TileType.Wall;
                }
                else
                {
                    Tile[y, x] = TileType.Empty;
                }
            }
        }
        GenerateBySizdWinder();
    }

    private void GenerateBySizdWinder()
    {
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                // coordinates with even, are walls
                if (x % 2 == 0 || y % 2 == 0)
                    Tile[y, x] = TileType.Wall;
                else
                    Tile[y, x] = TileType.Empty;
            }
        }

        //randomly carve passages, right or down
        for (int y = 0; y < Size; y++)
        {
            //before carving, save the count
            int count = 1;
            for (int x = 0; x < Size; x++)
            {
                //pass the wall coordinates
                if (x % 2 == 0 || y % 2 == 0)
                    continue;
                //rightest and lowest cell, skip
                if (x == Size - 2 && y == Size - 2)
                    continue;

                if(x == Size - 2) //last row, can only go right
                {
                    Tile[y + 1, x] = TileType.Empty;
                    continue;
                }
                if(y == Size - 2) //last row, can only go right
                {
                    Tile[y, x + 1] = TileType.Empty;
                    continue;
                }

                if(Random.Range(0, 2) == 0)
                {
                    Tile[y, x + 1] = TileType.Empty; //carve right
                    count++;
                }
                else
                {
                    Tile[y + 1, x - Random.Range(0, count) * 2] = TileType.Empty; //carve down
                    count = 1;
                }
            }
        }
    }

    public void Spawn() //Gen Maze Object
    {
        if (_maze != null)
            Despawn();

        _maze = new GameObject("Maze").transform;
        _maze.parent = transform;


        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            { 
                GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.transform.position = new Vector3(x, 0, -y);
                go.transform.parent = _maze;

                if(Tile[y, x] == TileType.Empty)
                {
                    go.transform.localScale = new Vector3(1, 0.1f, 1);
                }
                else if (Tile[y, x] == TileType.Wall)
                {
                    go.transform.localScale = new Vector3(1, 2, 1);
                }

                go.GetComponent<MeshRenderer>().sharedMaterial = GetTileColor(Tile[y, x]);
            }
        }
    }

    public Material GetTileColor(TileType type)
    {
        switch (type)
        {
            case TileType.Empty:
                return emptyMat;
            case TileType.Wall:
                return wallMat;
            default:
                return emptyMat;
        }
    }

    private void Despawn()
    {
        Destroy(_maze.gameObject);
        _maze = null;
    }
}
