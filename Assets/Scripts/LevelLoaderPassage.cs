using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using MoreMountains.CorgiEngine;

public class LevelLoaderPassage : MonoBehaviour {

	public string nextLevel = "The Dungeon";
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}


	void OnCollisionEnter2D (Collision2D col)
    {
		if(col.gameObject.CompareTag("Player")) {
			//Load next level
			//LoadSceneAsync();
			LoadingSceneManager.LoadScene(nextLevel);
		}
	}

	void OnTriggerEnter2D(Collider2D col) {
		if(col.gameObject.CompareTag("Player")) {
			LoadingSceneManager.LoadScene(nextLevel);
		}
	}

	/*IEnumerator LoadSceneAsync()
    {
        // The Application loads the Scene in the background as the current Scene runs.
        // This is particularly good for creating loading screens.
        // You could also load the Scene by using sceneBuildIndex. In this case Scene2 has
        // a sceneBuildIndex of 1 as shown in Build Settings.

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Level"+nextLevel);

        // Wait until the asynchronous scene fully loads
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }*/
}
