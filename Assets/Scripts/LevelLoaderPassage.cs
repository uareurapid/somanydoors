using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using MoreMountains.CorgiEngine;

public class LevelLoaderPassage : MonoBehaviour {

	public string nextLevel = "The Dungeon";

	public GameObject levelClearedAnimation;
	public float waitTimeBeforeLoadLevel = 4f; //how many seconds to wait
	// Use this for initialization
	void Start () {
		
		if(levelClearedAnimation == null) {
			levelClearedAnimation = GameObject.FindGameObjectWithTag("LevelCleared");
		}
	}
	
	// Update is called once per frame
	void Update () {
		
	}

    void LevelCleared() {

		if(levelClearedAnimation!=null) {
			LevelManager.Instance.FreezeCharacters();
			LevelManager.Instance.HideCharacters();
			levelClearedAnimation.SetActive(true);
			StartCoroutine(GoToNextLevel());
		}
		else {
			//just go
			LoadingSceneManager.LoadScene(nextLevel);
		}
	}

	IEnumerator GoToNextLevel() {

		yield return new WaitForSeconds(waitTimeBeforeLoadLevel);
		ScreenTransitionImageEffect trans = Camera.main.GetComponent<ScreenTransitionImageEffect>();
		trans.speedFactor *= 3;
		trans.CloseIn();
		yield return new WaitForSeconds(0.5f);
		Debug.Log("will load next scene: " + nextLevel);
		LoadingSceneManager.LoadScene(nextLevel);
	}

	void OnCollisionEnter2D (Collision2D col)
    {
		if(col.gameObject.CompareTag("Player")) {
			//Load next level
			//LoadSceneAsync();
			LevelCleared();
		}
	}

	void OnTriggerEnter2D(Collider2D col) {
		if(col.gameObject.CompareTag("Player")) {
			LevelCleared();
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
