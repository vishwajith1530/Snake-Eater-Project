using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
   
    public GameObject growthFood;
    public GameObject poisonFood;
    public BoxCollider2D gridArea;

    void Start()
    {
        SpawnFood();
    }

    public void SpawnFood()
    {
        Bounds bounds = gridArea.bounds;
        //
        float x = Mathf.Round(Random.Range(bounds.min.x, bounds.max.x));
        float y = Mathf.Round(Random.Range(bounds.min.y, bounds.max.y));
        //
        Instantiate(growthFood, new Vector3(x, y, 0), Quaternion.identity);
    }
    //
    public void SpawnPositionFood()
    {
        Bounds bounds = gridArea.bounds;
        //
        float x = Mathf.Round(Random.Range(bounds.min.x, bounds.max.x));
        float y = Mathf.Round(Random.Range(bounds.min.y, bounds.max.y));
        //
        Instantiate(poisonFood, new Vector3(x, y, 0), Quaternion.identity);
    }
}