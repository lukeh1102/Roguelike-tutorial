using UnityEngine;
using UnityEngine.Tilemaps;

public class BoardExitObject : CellObject
{
    public Tile exitTile;

    public override void Init(Vector2Int coord)
    {
        base.Init(coord);
        GameManager.Instance.boardManager.SetCellTile(coord, exitTile);
    }

    public override void PlayerEntered()
    {
        GameManager.Instance.NewLevel();
    }
}
