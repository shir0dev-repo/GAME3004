using System;
using UnityEngine;
using UnityEngine.UI;

public class Minimap : MonoBehaviour
{
    [SerializeField] private RawImage display;
    Texture2D mapTexture;
    
    private void OnEnable()
    {
        MazeGenerator.OnMazeGenerated += LoadMinimap;
    }

    private void LoadMinimap(Vector2Int spawnPoint)
    {
        MazeGenerator.Cell[,] cells = FindFirstObjectByType<MazeGenerator>().Grid;
        int width = cells.GetLength(0);
        int height = cells.GetLength(1);
        this.mapTexture = new Texture2D(width * 2, height * 2);
        Color32[] filledCell = new Color32[4];
        Color32[] emptyCell = new Color32[4];
        
        Array.Fill(filledCell, Color.white);
        Array.Fill(filledCell, Color.black);
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (cells[x, y].IsTile == true)
                {
                    mapTexture.SetPixels32(x * 2, y * 2, 2, 2, filledCell);
                }
                else
                {
                    mapTexture.SetPixels32(x * 2, y * 2, 2, 2, emptyCell);
                }
            }
        }

        mapTexture.Apply();
        display.texture = mapTexture;
    }
}
