using Mono.Cecil;
using UnityEngine;
using UnityEngine.Rendering;

public class BlockScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject blocks;
    void Start()
    {
        for(int i = 0; i < 10; i++)
        {
            for(int j = 0; j < 10; j++)
            {
                Vector3 position = new Vector3(i, 0, j);
                Instantiate(blocks, position, Quaternion.identity);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
