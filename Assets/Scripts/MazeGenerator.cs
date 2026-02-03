using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Random = UnityEngine.Random;

public class MazeGenerator : MonoBehaviour
{
    const int GRID_SIZE = 30;

    class Cell
    {
        public Vector2Int Position;
        public bool Visited;
        public bool IsTile;
    }

    Cell[,] _grid;

    [SerializeField] private GameObject _wallPF;
    [SerializeField] private GameObject _groundPF;
    
    public static Action<Vector2Int> OnMazeGenerated;

    private void Start()
    {
        InitGrid();
        StartCoroutine(Generate());
    }

    private void InitGrid()
    {
        _grid = new Cell[GRID_SIZE, GRID_SIZE];
        for (int x = 0; x < GRID_SIZE; x++)
        {
            for (int y = 0; y < GRID_SIZE; y++)
            {
                _grid[x, y] = new Cell { Position = new Vector2Int(x, y), Visited = false, IsTile = false };
            }
        }
    }

    Cell[] GetNeighbours(Cell cell)
    {
        int x = cell.Position.x;
        int y = cell.Position.y;

        List<Cell> neighbours = new();
        Vector2Int i0 = new Vector2Int(x, y + 1);
        Vector2Int i1 = new Vector2Int(x + 1, y);
        Vector2Int i2 = new Vector2Int(x, y - 1);
        Vector2Int i3 = new Vector2Int(x - 1, y);
        if (ValidPosition(i0))
            neighbours.Add(_grid[i0.x, i0.y]);
        if (ValidPosition(i1))
            neighbours.Add(_grid[i1.x, i1.y]);
        if (ValidPosition(i2))
            neighbours.Add(_grid[i2.x, i2.y]);
        if (ValidPosition(i3))
            neighbours.Add(_grid[i3.x, i3.y]);
        
        return neighbours.ToArray();
    }

    private void UpdateGrid(Cell cell)
    {
        _grid[cell.Position.x, cell.Position.y] = cell;
    }

    public IEnumerator Generate()
    {
        List<Cell> wallList = new();
        List<Cell> visitedList = new();
        List<Cell> tileList = new();

        int firstX = Random.Range(1, GRID_SIZE - 1);
        int firstY = Random.Range(1, GRID_SIZE - 1);

        _grid[firstX, firstY].Visited = true;
        _grid[firstX, firstY].IsTile = true;
        visitedList.Add(_grid[firstX, firstY]);
        tileList.Add(_grid[firstX, firstY]);

        Cell[] neighbours = GetNeighbours(_grid[firstX, firstY]);

        wallList.AddRange(neighbours);
        
        while (wallList.Count > 0)
        {
            Cell selected = wallList[Random.Range(0, wallList.Count)];
            
            neighbours = GetNeighbours(selected);
            int neighbourTileCount = 0;
            foreach (var neighbour in neighbours)
            {
                if (neighbour == null) continue;
                if (tileList.Contains(neighbour))
                    neighbourTileCount++;
                
            }

            selected.Visited = true;

            if (neighbourTileCount == 1)
            {
                selected.IsTile = true;
                foreach (var neighbour in neighbours)
                {
                    if (neighbour.IsTile) continue;
                    wallList.Add(neighbour);
                }

                tileList.Add(selected);
            }

            wallList.Remove(selected);
            visitedList.Add(selected);
            UpdateGrid(selected);
            yield return null;
        }

        foreach (var cell in tileList)
        {
            GameObject tile = Instantiate(_groundPF, transform);
            tile.transform.position = new Vector3(cell.Position.x * 2, 0, cell.Position.y * 2);
            yield return new WaitForSeconds(0.02f);
        }

        for (int x = 0; x < GRID_SIZE; x++)
        {
            for (int y = 0; y < GRID_SIZE; y++)
            {
                if (!_grid[x, y].IsTile)
                {
                    GameObject tile = Instantiate(_wallPF, transform);
                    tile.transform.position = new Vector3(x * 2, 0, y * 2);
                }
            }
        }

        OnMazeGenerated?.Invoke(new Vector2Int(firstX, firstY));
    }

    private static bool ValidPosition(Vector2Int pos)
    {
        return pos.x >= 0 && pos.y >= 0 && pos.x < GRID_SIZE && pos.y < GRID_SIZE;
    }
}
