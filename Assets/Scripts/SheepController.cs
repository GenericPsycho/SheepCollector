using UnityEngine;
using UnityEngine.UI;

public class SheepController : MonoBehaviour
{
    public int sheepID, chainNumber;
    public bool hasGem, chain = 1;
    public Color[] debugColors = new Color[11];
    public SpriteRenderer debugSprite;
    
    void Start()
    {
        sheepID = Random.Range(0, 10);
    }

    void Update()
    {
        chain = chainNumber > 2;
        debugSprite.color = debugColors[chain ? 10, sheepID];
    }
}
