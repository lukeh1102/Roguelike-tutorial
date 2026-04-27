using UnityEngine;
using UnityEngine.Tilemaps;

public class WallObject : CellObject
{
    public Tile obstacleTile;
    public Tile damagedObstacleTile;
    public int maxHealth = 2;

    private Tile m_OriginalTile;
    private int m_CurrentHealth;

    public override void Init(Vector2Int coord)
    {
        base.Init(coord);

        m_CurrentHealth = maxHealth;

        m_OriginalTile = GameManager.Instance.boardManager.GetCellTile(coord);
        GameManager.Instance.boardManager.SetCellTile(coord, obstacleTile);
    }

    public override bool PlayerWantsToEnter()
    {   
        GameManager.Instance.playerController.Attack();
        m_CurrentHealth -= 1;
        if (m_CurrentHealth == 1)
        {
            GameManager.Instance.boardManager.SetCellTile(new Vector2Int(m_Cell.x, m_Cell.y), damagedObstacleTile);
            return false;
        }
        else if(m_CurrentHealth < 0)
        {
            return false;
        }
        else
        {
            Destroy(gameObject);
            GameManager.Instance.boardManager.SetCellTile(new Vector2Int(m_Cell.x, m_Cell.y), m_OriginalTile);
            return true;
        }
    }
}
