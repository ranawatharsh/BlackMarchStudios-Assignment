using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float movespeed = 5.0f;
    public bool ismoving=false;
    public PathFinder pathfinder;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && ismoving == false)
        {
            RaycastHit hit;
            Vector3 mousePos = Input.mousePosition; //getting the mouse pointer transform

            Ray ray = Camera.main.ScreenPointToRay(mousePos); //creating a ray from the mousepos


            if (Physics.Raycast(ray, out hit))
            {
                Vector3 cubepos = hit.transform.position;
                Vector2Int targetPos = new Vector2Int(
                Mathf.RoundToInt(cubepos.x),
                Mathf.RoundToInt(cubepos.z)
            );
                Vector2Int startPos = new Vector2Int(
               Mathf.RoundToInt(transform.position.x),
               Mathf.RoundToInt(transform.position.z)
           );
                List<Vector2Int> path = pathfinder.FindPath(startPos, targetPos);
                if (path != null)
                {
                    StartCoroutine(MoveAlongPath(path));
                }
            }
           
           
        }
    }
    IEnumerator MoveAlongPath(List<Vector2Int> path)
    {
        ismoving = true;

        foreach (Vector2Int waypoint in path)
        {
            Vector3 targetWorldPos = new Vector3(waypoint.x, transform.position.y, waypoint.y);

            while (Vector3.Distance(transform.position, targetWorldPos) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetWorldPos, movespeed * Time.deltaTime);
                yield return null;
            }

            transform.position = targetWorldPos;
        }

        ismoving = false;
    }
}
