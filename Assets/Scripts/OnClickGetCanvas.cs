using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic; 

public class OnClickGetCanvas : MonoBehaviour
{
    public GameObject canvasToActivate;

    private void OnMouseDown()
    {
        if (canvasToActivate != null)
        {
            canvasToActivate.SetActive(true);
        }
    }

}

