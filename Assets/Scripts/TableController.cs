using UnityEngine;
using System.Collections;

public class TableController : MonoBehaviour
{
    public int gridSize;
    public GameObject sheepPrefab;
    private SheepController[,] sheepArr;

    void Start()
    {
        sheepArr = new SheepController[gridSize, gridSize];
        for(int i = 0; i < gridSize; i++)
        {
            for(int j = 0; j < gridSize; j++)
            {
                sheepArr[j,i] = Instantiate(sheepPrefab, new Vector3(((gridSize + 1.0f) / 2 - (gridSize - j)), (-(gridSize + 1.0f) / 2 + (gridSize - i)), 0.0f), Quaternion.identity).GetComponent<SheepController>();
                sheepArr[j,i].gameObject.transform.SetParent(GameObject.FindGameObjectWithTag("GameController").transform, false);
            }
        }
    }

    void Update()
    {
        
    }

    void sheepEvaluate()
    {
        for(int i = 0; i < gridSize; i++)
        {
            for(int j = 0; j < gridSize; j++)
            {
                
            }
        }
    }
}
