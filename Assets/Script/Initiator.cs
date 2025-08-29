using UnityEngine;

public class Initiator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject playerprefab;
    public GameObject enemyPrefab;
    void Start()
    {
        Instantiate(playerprefab,new Vector3(0f,1.5f,0f), Quaternion.identity);
        Instantiate(enemyPrefab, new Vector3(6f, 1.5f, 5f), Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
