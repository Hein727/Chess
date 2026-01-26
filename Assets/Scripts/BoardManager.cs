using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Audio.ProcessorInstance;

public class BoardManager : MonoBehaviour
{
    public int width = 10;
    public int height = 10;

    public GameObject PlayerWarship;
    public GameObject EnemyWarship;
    public GameObject PlayerKing;
    public GameObject EnemyKing;

    public static BoardManager Instance;

    GameObject[,] board;

    // 0 = empty, 1 = piece
    int[,] bitmap =
    {
        {0,0,0,0,0,0,0,0,0,0},
        {0,1,0,0,0,0,1,0,0,0},
        {0,0,0,0,0,0,0,0,0,0},
        {0,0,1,0,0,0,0,0,0,0},
        {0,0,0,0,0,1,0,0,0,0},
        {0,0,0,0,0,0,0,0,0,0},
        {0,0,0,1,0,0,0,0,0,0},
        {0,0,0,0,0,0,0,0,0,0},
        {0,0,0,0,1,0,0,0,0,0},
        {0,0,0,0,0,0,0,0,0,0},
    };

    void Awake()
    {
        Instance = this;
        board = new GameObject[width, height];
    }

    void Start()
    {
        DrawBoard();
        SpawnFromBitmap();
    }

    public GameObject Tile;

    void DrawBoard()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Instantiate(
                Tile,
                new Vector3(x + 0.5f, 0, y + 0.5f),
                Quaternion.identity,
                transform
                );
            }
        }
    }


    void SpawnFromBitmap()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (bitmap[y, x] == 1)
                {
                    SpawnPlayerWarship(x, y);
                }
                if(bitmap[y, x] == 2)
                {
                    SpawnEnemyWarship(x, y);
                }
                if(bitmap[y, x] == 3)
                {
                    SpawnPlayerKing(x, y);
                }
                if (bitmap[y, x] == 4)
                {
                    SpawnEnemyKing(x, y);
                }
            }
        }
    }

    void SpawnPlayerWarship(int x, int y)
    {
        GameObject obj = Instantiate(
            PlayerWarship,
           new Vector3(x + 0.5f, 0, y + 0.5f),
            Quaternion.identity
        );

        board[x, y] = obj;

        Piece p = obj.GetComponent<Piece>();
        p.boardPos = new Vector2Int(x, y);
    }

    void SpawnEnemyWarship(int x, int y)
    {
        GameObject obj = Instantiate(
            PlayerWarship,
           new Vector3(x + 0.5f, 0, y + 0.5f),
            Quaternion.identity
        );

        board[x, y] = obj;

        Piece p = obj.GetComponent<Piece>();
        p.boardPos = new Vector2Int(x, y);
    }

    void SpawnPlayerKing(int x, int y)
    {
        GameObject obj = Instantiate(
            PlayerWarship,
            new Vector3(x + 0.5f, 0, y + 0.5f),
            Quaternion.identity
        );

        board[x, y] = obj;

        Piece p = obj.GetComponent<Piece>();
        p.boardPos = new Vector2Int(x, y);
    }

    void SpawnEnemyKing(int x, int y)
    {
        GameObject obj = Instantiate(
            PlayerWarship,
            new Vector3(x + 0.5f, 0, y + 0.5f),
            Quaternion.identity
        );

        board[x, y] = obj;

        Piece p = obj.GetComponent<Piece>();
        p.boardPos = new Vector2Int(x, y);
    }

    public bool MovePiece(Piece piece, Vector2Int dir)
    {
        Vector2Int target = piece.boardPos + dir;

        if (target.x < 0 || target.y < 0 ||
            target.x >= width || target.y >= height)
            return false;

        if (board[target.x, target.y] != null)
            return false;

        board[piece.boardPos.x, piece.boardPos.y] = null;
        board[target.x, target.y] = piece.gameObject;

        piece.boardPos = target;
        piece.transform.position = new Vector3(target.x + 0.5f, 0, target.y + 0.5f);

        return true;
    }

    Vector3 BoardToWorld(int x, int y)
    {
        return new Vector3(x + 0.5f, 0, y + 0.5f);
    }
}