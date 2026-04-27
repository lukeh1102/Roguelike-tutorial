using UnityEngine;

public class CellObject : MonoBehaviour
{
   protected Vector2Int m_Cell;

   public virtual void Init(Vector2Int coord)
   {
      m_Cell = coord;
   }
   //Called when the player enter the cell in which that object is
   public virtual void PlayerEntered()
   {
      
   }

   public virtual bool PlayerWantsToEnter()
   {
      return true;
   }
}