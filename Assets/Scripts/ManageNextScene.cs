using UnityEngine;
using UnityEngine.SceneManagement;

public class ManageNextScene : MonoBehaviour


{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit, 100.0f))
            {
                //Replace this with whatever logic you want to use to validate the objects you want to click on
                if(hit.collider.gameObject.tag == "Clickable")
                {
                    SceneManager.LoadScene("Lily_FinalScene");
                }
            }
        }
    }
}


