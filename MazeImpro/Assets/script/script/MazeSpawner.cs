using UnityEngine;
using System.Collections.Generic;

public class MazeSpawner : MonoBehaviour
{
    public Cell CellPrefab;
    public Vector3 CellSize = new Vector3(1, 1, 0);
    
    List<GameObject> listspawn = new List<GameObject>();
    public Maze maze;
    int randomChislo;
    private void Start()
    {
        MazeGenerator generator = new MazeGenerator();
        maze = generator.GenerateMaze();
        for (int x = 0; x < maze.cells.GetLength(0); x++)
        {
            for (int y = 0; y < maze.cells.GetLength(1); y++)
            {
                Cell c = Instantiate(CellPrefab, new Vector3(x * CellSize.x, y * CellSize.y, y * CellSize.z), Quaternion.identity);

                c.WallLeft.SetActive(maze.cells[x, y].WallLeft);
                c.WallBottom.SetActive(maze.cells[x, y].WallBottom);


                //if (listspawn.Count <= 20)
                //{  
                randomelements(c.SpawnSphere, random(20));
                randomelements(c.Lamp1, random(20));
                randomelements(c.Lamp2, random(30));
                //else
                //{


                //    //listspawn.Add(c.SpawnSphere);
                //}

                //else{
                //    Destroy(c.SpawnSphere);
                //}
            }
        }
    }
    private int random(int count)
    {
        return Random.Range(0, count);
    }
    private void randomelements(GameObject gameObject, int count)
    {
        
        if (randomChislo <= count - 1)
        {
            Destroy(gameObject);
            Debug.Log("удаление");
        }
    }
}