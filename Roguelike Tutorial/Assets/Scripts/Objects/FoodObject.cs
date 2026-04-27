using UnityEngine;

public class FoodObject : CellObject
{
    public int foodValue;
    public override void PlayerEntered()
    {
        Destroy(gameObject);
        GameManager.Instance.ChangeFood(foodValue);
    }
}