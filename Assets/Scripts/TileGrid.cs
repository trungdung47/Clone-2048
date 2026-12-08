using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class TileGrid : MonoBehaviour
{
    public TileRow[] rows {get; private set;}
    
    
    public TileCell [] cells {get; private set;}
    
    public int size => cells.Length;
    public int height => rows.Length;
    public int width => size / height;

    private void Awake()
    {
        rows = GetComponentsInChildren<TileRow>();
        cells = GetComponentsInChildren<TileCell>();
    }

    private void Start()
    {
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].cells.Length; x++)
            {
                rows[y].cells[x].cooridnates = new Vector2Int(x, y);
            }
        }
        
    }

    public TileCell GetCell(int x, int y)
    {
        if (x >=0 && x < width && y >=0 && y < height)
        {
            return rows[y].cells[x];
        }
        else
        {
            return null;
        }
    }

    public TileCell GetCell(Vector2Int coordinates)
    {
        return GetCell(coordinates.x, coordinates.y);
    }

    public TileCell GetAdjacentCell(TileCell cell, Vector2Int direction)
    {
        Vector2Int cooridnates = cell.cooridnates;
        cooridnates.x += direction.x;
        cooridnates.y -= direction.y;
        
        return GetCell(cooridnates);
    }

    public TileCell GetRandomEmptyCell()
    {
        int index = Random.Range(0, cells.Length);
        int staringIndex = index;

        while (cells[index].Occupied) // vong lap kiem tra 
        {
            index++;
            if(index >= cells.Length)
            {
                index = 0;
            }

            if (index == staringIndex)
            {
                return null;
            }
        }
        
        return cells[index];
    }
    
    
}
