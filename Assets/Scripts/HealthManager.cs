using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.CorgiEngine;

public class HealthManager : MonoBehaviour {

	private static HealthManager instance;
	public UnityEngine.UI.Image [] life;
	public UnityEngine.UI.Text numLifesText;
	public UnityEngine.UI.Text numDeathsText;
	public GameObject SecondaryUICamera;

	public int maxWrongPaths = 10;
	private const int MAX_NUM_LIFES = 5;
	public int numLifes = 5;

	private int numWrongPaths = 0;
	private bool isDying = false;
	//avoid kill when being killed already
	// Use this for initialization
	void Start () {

		ReviveAllLifes();
	}

	void Awake()
	{
		// Register the singleton
		if(instance!=null) {
			Debug.Log("There is another instance special effects running");
		}
		else {
			instance = this;
		}
		
	}

	void UpdateNumDeaths() {
		int numDeaths =  PlayerPrefs.GetInt("NUM_DEATHS", 0);
		numDeathsText.text = string.Format("x {0}", numDeaths);
	}

	public void WakeUpFromTheDeaths() {
		isDying = false;
		Camera.main.GetComponent<ScreenTransitionImageEffect>().ResetUIContainerMovement();
	}

	//cannot kill it if already dying
	public bool isCurrentlyDying() {
		return isDying;
	}

	public void TakeOneLife() {

		int numDeaths =  PlayerPrefs.GetInt("NUM_DEATHS", 0);
		numDeaths += 1;
		PlayerPrefs.SetInt("NUM_DEATHS", numDeaths);
		
		if(numLifes > 0 ) {
			numLifes = numLifes - 1;
			ResetWrongPaths();
			isDying = true;
		}
		else {
			TakeOAllLifes();
			isDying = true;
		}

		UpdateNumLifes();
		numDeathsText.text = string.Format("x {0}", numDeaths);
	}

	public void ResetWrongPaths() {
		numWrongPaths = 0; 
		//RESET THIS ONE
	}

	public bool HasMoreLifes() {
		return numLifes > 0;
	}

	void UpdateNumLifes() {
		if(numLifes == MAX_NUM_LIFES) {
			foreach(UnityEngine.UI.Image image in life) {
				image.enabled = true;
			}
		}
		else if(numLifes == MAX_NUM_LIFES - 1) { //4
			life[0].enabled = true;
			life[1].enabled = true;
			life[2].enabled = true;
			life[3].enabled = true;
			life[4].enabled = false;
		}
		else if(numLifes == 3) {

			life[0].enabled = true;
			life[1].enabled = true;
			life[2].enabled = true;
			life[3].enabled = false;
			life[4].enabled = false;
		}
		else if (numLifes == 2)
		{

			life[0].enabled = true;
			life[1].enabled = true;
			life[2].enabled = false;
			life[3].enabled = false;
			life[4].enabled = false;
		}
		else if (numLifes == 1)
		{

			life[0].enabled = true;
			life[1].enabled = false;
			life[2].enabled = false;
			life[3].enabled = false;
			life[4].enabled = false;
		}
		else {
			//0
			foreach(UnityEngine.UI.Image image in life) {
				image.enabled = false;
			}
		}

		
		numLifesText.text = string.Format("x {0}", numLifes);
	}

	public void ReviveOneLife() {
		if(numLifes < MAX_NUM_LIFES) {
			numLifes += 1;
		}
		UpdateNumLifes();
		
	}

	public void incrementWrongPathCounter(){
		numWrongPaths += 1;
	}

	public int getRemainingNumWrongPaths() {

		Debug.Log("MAX WRONG PATHS: " + maxWrongPaths + " NUM WRONG PATHS: " + numWrongPaths); 
		int remaining = maxWrongPaths - numWrongPaths;
		if(remaining < 0) {
			remaining = 0;
		}
		Debug.Log("REMAINING: " + remaining);
		return remaining;
	}

	public void ReviveAllLifes() {
		isDying = false;
		numWrongPaths = 0;
		numLifes = MAX_NUM_LIFES;
		UpdateNumLifes();
		SecondaryUICamera.GetComponentInChildren<UnityEngine.UI.Text>().text = "Get Ready!";
		UpdateNumDeaths();
	}

	public void TakeOAllLifes() {
		numLifes = 0;
		isDying = true;
		Debug.Log("PLAYER SHOULD BE DEAD NOW!!");
		UpdateNumLifes();

	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public static HealthManager Instance {
		get
		{
			if (instance == null)
			{
				instance = (HealthManager)FindObjectOfType(typeof(HealthManager));
				if (instance == null)
					instance = (new GameObject("HealthManager")).AddComponent<HealthManager>();
			}
			return instance;
		}
	}

	public void ShowGameOver(){
		//TODO this line was commented
		//SecondaryUICamera.GetComponentInChildren<UnityEngine.UI.Text>().text = "Game Over!";
		StartCoroutine(OpenOutAndShowMenu(2.0f));
	}

	IEnumerator OpenOutAndShowMenu(float wait) {
		yield return new WaitForSeconds(wait);
		Camera.main.GetComponent<ScreenTransitionImageEffect>().OpenOut();
		//TODO call the other menu stuff
		GUIManager.Instance.setGameOverText();
		//Show Pause Menu
		GUIManager.Instance.SetPause(true);
		//set timescale to 0
		GameManager.Instance.Pause();	
	}
}
