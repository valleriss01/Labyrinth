using System.Collections.Generic;
using UnityEngine;

public class LabScript : MonoBehaviour
{
    [Header("Размеры лабиринта")]
    public int width = 20;
    public int height = 20;
    public float cellSize = 3f;

    [Header("Префабы")]
    public GameObject wallPrefab;
    public GameObject floorPrefab;

    [Header("Длина стены (мировых единиц)")]
    public float wallLength = 3f;

    private class Cell
    {
        public bool visited;
        public bool[] walls = { true, true, true, true }; 
    }

    private Cell[,] cells;

    void Start()
    {
        GenerateMaze();
    }

    void GenerateMaze()
    {

        cells = new Cell[width, height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                cells[x, y] = new Cell();

        Carve(0, 0);
        cells[width - 1, height - 1].walls[0] = false;

        RemoveDeadEnds();

        BuildFloor();
        BuildWalls();
    }

    void Carve(int x, int y)
    {
        cells[x, y].visited = true;
        int[] dirs = { 0, 1, 2, 3 };
        Shuffle(dirs);

        foreach (int dir in dirs)
        {
            int nx = x, ny = y;
            if (dir == 0) ny++;
            else if (dir == 1) nx++;
            else if (dir == 2) ny--;
            else if (dir == 3) nx--;

            if (nx >= 0 && nx < width && ny >= 0 && ny < height && !cells[nx, ny].visited)
            {
                cells[x, y].walls[dir] = false;
                cells[nx, ny].walls[(dir + 2) % 4] = false;
                Carve(nx, ny);
            }
        }
    }

    void RemoveDeadEnds()
    {
        var deadEnds = new List<Vector2Int>();
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                if (OpenCount(x, y) == 1)
                    deadEnds.Add(new Vector2Int(x, y));

        while (deadEnds.Count > 0)
        {
            var cell = deadEnds[Random.Range(0, deadEnds.Count)];
            deadEnds.Remove(cell);
            int x = cell.x, y = cell.y;

            var closed = new List<int>();
            for (int d = 0; d < 4; d++)
            {
                int nx = x, ny = y;
                if (d == 0) ny++;
                else if (d == 1) nx++;
                else if (d == 2) ny--;
                else if (d == 3) nx--;

                if (nx >= 0 && nx < width && ny >= 0 && ny < height && cells[x, y].walls[d])
                    closed.Add(d);
            }

            if (closed.Count == 0) continue;
            int dir = closed[Random.Range(0, closed.Count)];
            int ax = x, ay = y;
            if (dir == 0) ay++;
            else if (dir == 1) ax++;
            else if (dir == 2) ay--;
            else if (dir == 3) ax--;

            cells[x, y].walls[dir] = false;
            cells[ax, ay].walls[(dir + 2) % 4] = false;
        }
    }

    int OpenCount(int x, int y)
    {
        int cnt = 0;
        for (int d = 0; d < 4; d++)
            if (!cells[x, y].walls[d])
                cnt++;
        return cnt;
    }

    void BuildWalls()
    {
        var parent = new GameObject("MazeWalls").transform;
        parent.parent = transform;

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                Vector3 basePos = transform.position + new Vector3(x * cellSize, 0, y * cellSize);
                // North
                if (cells[x, y].walls[0])
                    InstantiateWall(
                        basePos + new Vector3(0, 0, cellSize / 2),
                        Quaternion.identity,
                        parent);
                // East
                if (cells[x, y].walls[1])
                    InstantiateWall(
                        basePos + new Vector3(cellSize / 2, 0, 0),
                        Quaternion.Euler(0, 90, 0),
                        parent);
                // South
                if (cells[x, y].walls[2])
                    InstantiateWall(
                        basePos + new Vector3(0, 0, -cellSize / 2),
                        Quaternion.identity,
                        parent);
                // West
                if (cells[x, y].walls[3])
                    InstantiateWall(
                        basePos + new Vector3(-cellSize / 2, 0, 0),
                        Quaternion.Euler(0, 90, 0),
                        parent);
            }
    }

    void BuildFloor()
    {
        if (floorPrefab == null) return;
        var parent = new GameObject("MazeFloor").transform;
        parent.parent = transform;

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                Vector3 pos = transform.position + new Vector3(x * cellSize, -0.01f, y * cellSize);
                var f = Instantiate(floorPrefab, pos, Quaternion.identity, parent);
                f.transform.localScale = Vector3.one * cellSize;
            }
    }

    void InstantiateWall(Vector3 pos, Quaternion rot, Transform parent)
    {
        var w = Instantiate(wallPrefab, pos, rot, parent);
        var scale = w.transform.localScale;
        scale.x = wallLength;
        w.transform.localScale = scale;
    }

    void Shuffle(int[] arr)
    {
        for (int i = arr.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int tmp = arr[i];
            arr[i] = arr[j];
            arr[j] = tmp;
        }
    }
}