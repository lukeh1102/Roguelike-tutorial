using System.Collections.Generic;
using System.Data.Common;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BoardManager : MonoBehaviour
{
    public int levelWidth;
    public int levelHeight;
    public int foodCount = 5;
    public int minWallCount = 6;
    public int maxWallCount = 10;
    public Tile[] groundTiles;
    public Tile[] wallTiles;
    public FoodObject[] foodPrefabs;
    public WallObject[] wallPrefabs;
    public BoardExitObject exitPrefab;

    private Tilemap m_Tilemap;
    private Grid m_grid;
    private List<Vector2Int> m_emptyCellsList;

    

    //New class object for cellData
    public class CellData
    {
        public bool passable;
        public CellObject containedObject;
    }

    //Create a 2D array of type CellData, named m_BoardData. ("m_" is coding convention for member variable)
    private CellData[,] m_boardData;

    public PlayerController player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void init()
    {
        m_Tilemap = GetComponentInChildren<Tilemap>();
        m_boardData = new CellData[levelWidth, levelHeight];
        m_grid = GetComponentInChildren<Grid>();
        m_emptyCellsList = new List<Vector2Int>();
    

        //Depending on coordinates, selects a random tile from wallTiles or groundTiles, then sets it in the tile map game object.
        //Also creates a CellData object in the m_BoardData array and sets whether the cell is passable or not
        for(int y = 0; y < levelHeight; ++y)
        {
            for(int x = 0; x < levelWidth; ++x)
            {
                Tile tile;
                //Creating actual cellData object at the index of the current cell in the array
                m_boardData[x, y] = new CellData();

                if(x == 0 || y == 0 || x == levelWidth - 1 || y == levelHeight - 1)
                {
                    tile = wallTiles[Random.Range(0, wallTiles.Length)];
                    m_boardData[x, y].passable = false;
                }
                else
                {
                    tile = groundTiles[Random.Range(0, groundTiles.Length)];
                    m_boardData[x, y].passable = true;
                    m_emptyCellsList.Add(new Vector2Int(x,y));
                }
                SetCellTile(new Vector2Int(x, y), tile);
            }
        }
        m_emptyCellsList.Remove(new Vector2Int(1,1));//Player Spawn

        Vector2Int endCoord = new Vector2Int(levelWidth - 2, levelHeight -2);
        m_emptyCellsList.Remove(endCoord);
        AddObjectToTile(Instantiate(exitPrefab), endCoord);

        GenerateWalls();
        GenerateFood();
    }

    public void ClearBoard()
    {
        if(m_boardData == null)
        {
            return;
        }
        for(int y = 0; y <levelHeight; ++y)
        {
            for(int x = 0; x < levelWidth; ++x)
            {
                SetCellTile(new Vector2Int(x, y), null);
                CellData cellData = m_boardData[x, y];
                if (cellData.containedObject != null)
                {
                    //CAREFUL! Destroy the GameObject NOT just cellData.ContainedObject
                    //Otherwise what you are destroying is the JUST CellObject COMPONENT
                    //and not the whole gameobject with sprite
                    Destroy(cellData.containedObject.gameObject);
                }
            }
        }
    }

    void GenerateFood()
    {
        //Selects a random index from list of empty cells, assign its coords to a vector then removes the cell from the list.
        //With the cell coordinates selected find the corresponding cell in the gameboard
        //Selects a random food prefab and spawns it in the cell found previously
        FoodObject foodPrefab;
        for(int i=0; i<foodCount; ++i)
        {
            int randomIndex = Random.Range(0, m_emptyCellsList.Count);
            Vector2Int coord = m_emptyCellsList[randomIndex];
            m_emptyCellsList.RemoveAt(randomIndex);

            foodPrefab = foodPrefabs[Random.Range(0, foodPrefabs.Length)];
            FoodObject newFood = Instantiate(foodPrefab);
            AddObjectToTile(newFood, coord);

        }
    }

    void GenerateWalls()
    {
        WallObject wallPrefab;
        int wallCount = Random.Range(minWallCount, maxWallCount);
        {
            for (int i = 0; i < wallCount; ++i)
            {
                int randomIndex = Random.Range(0, m_emptyCellsList.Count);
                Vector2Int coord = m_emptyCellsList[randomIndex];
                m_emptyCellsList.RemoveAt(randomIndex);

                wallPrefab = wallPrefabs[Random.Range(0, wallPrefabs.Length)];
                WallObject newWall = Instantiate(wallPrefab);
                AddObjectToTile(newWall, coord);
            }
        }
    }

    //These methods take in a vector <x, y> with coordinates for a cell on the board
    //CellToWorld uses built in method to convert the cell array coordiantes to the coordinates 
    //for the center of the cell relative to the game world
    public Vector3 CellToWorld(Vector2Int cellIndex)
    {
        return m_grid.GetCellCenterWorld((Vector3Int)cellIndex);
    }

    //GetCellData when given a valid cell coordinate returns the cellData object from the m_BoardData[x,y] array which allows
    //you to access the object variables like passable
    public CellData GetCellData(Vector2Int cellIndex)
    {
        //If cell is outside of the board return null
        if (cellIndex.x < 0 || cellIndex.x >= levelWidth || cellIndex.y < 0 || cellIndex.y >= levelHeight)
        {
            return null;
        }

        return m_boardData[cellIndex.x, cellIndex.y];
    }

    public void SetCellTile(Vector2Int cellIndex, Tile tile)
    {
        m_Tilemap.SetTile(new Vector3Int(cellIndex.x, cellIndex.y, 0), tile);
    }

    public Tile GetCellTile(Vector2Int cellIndex)
    {
        return m_Tilemap.GetTile<Tile>(new Vector3Int(cellIndex.x, cellIndex.y, 0));
    }

    public void AddObjectToTile(CellObject obj, Vector2Int coord)
    {
        CellData cell = m_boardData[coord.x, coord.y];
        obj.transform.position = CellToWorld(coord);
        cell.containedObject = obj;
        obj.Init(coord);

    }

    
}
