using UnityEngine;
using TMPro;
public class RayCast : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Canvas ui; //actual cannvas prefab
    private Canvas currentUI; // to temporaryily store the canvas
    [SerializeField] TextMeshProUGUI posText;
    public PlayerMovement playermov;
    void Start()
    {
        currentUI = Instantiate(ui); //to avoid re instantiate everytime we initiate only once 
        posText = currentUI.transform.GetChild(0).transform.GetChild(1).GetComponent<TextMeshProUGUI>();
       
        ui.enabled = false; //hide ui when mouse not on it 
    }

    // Update is called once per frame
    void Update()
    {


        if (playermov.ismoving == false)
        {
            RaycastHit hit;
            Vector3 mousePos = Input.mousePosition; //getting the mouse pointer transform

            Ray ray = Camera.main.ScreenPointToRay(mousePos); //creating a ray from the mousepos


            if (Physics.Raycast(ray, out hit))
            {
                Vector3 cubepos = hit.transform.position; //getting location of the cubes
                Vector3 uiPos = new Vector3(cubepos.x, 1.0f, cubepos.z); //calculating the ui position 
                posText.text = "Name: " + hit.transform.name + "\n" + "Postion: " + hit.transform.position;
                currentUI.transform.position = uiPos; //assiging the ui position 
                currentUI.enabled = true; //ui shown


            }
        }
        else
        {
            currentUI.enabled = false;

        }
        

    }
}