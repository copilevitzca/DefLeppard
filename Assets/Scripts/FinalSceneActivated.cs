using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class FinalSceneActivated : MonoBehaviour


{
[SerializeField]
private string Lily_FinalScene;

private void OnCollisionEnter2D(Collision2D collision)
{
   if (collision.gameObject.CompareTag("CharacterCamera"))
      SceneManager.LoadScene(Lily_FinalScene);
}
}