using UnityEngine;

public class ManageCameraCharacter : MonoBehaviour

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public float speed = 10.0f;
    
    void Update()
    {
       {
	    if(Input.GetKey(KeyCode.RightArrow))
	    {
		transform.Translate(new Vector3(speed * Time.deltaTime,0,0));
	    }
	    if(Input.GetKey(KeyCode.LeftArrow))
	    {
		transform.Translate(new Vector3(-speed * Time.deltaTime,0,0));
	    }
	    if(Input.GetKey(KeyCode.DownArrow))
	    {
		transform.Translate(new Vector3(-speed * Time.deltaTime,0,-1));
	    }
	    if(Input.GetKey(KeyCode.UpArrow))
	    {
		transform.Translate(new Vector3(speed * Time.deltaTime,0,1));
	    }
        } 
    }
}

