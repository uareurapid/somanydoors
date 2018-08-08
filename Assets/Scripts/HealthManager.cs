using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.CorgiEngine;

public class HealthManager : MonoBehaviour {

	private static HealthManager instance;
	public UnityEngine.UI.Image life;
	public UnityEngine.UI.Text numLifesText;
	public UnityEngine.UI.Text numDeathsText;
	public GameObject SecondaryUICamera;

	private const int MAX_NUM_LIFES = 3;
	public int numLifes = 3;

	//private int numDeaths = 0;

	private bool isDying = false;
	//avoid kill when being killed already
	// Use this for initialization
	void Start () {
		numLifes = MAX_NUM_LIFES;
		//ReviveAllLifes();
		UpdateNumLifes();
		UpdateNumDeaths();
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
			isDying = true;
		}
		else {
			TakeOAllLifes();
			isDying = true;
		}

		UpdateNumLifes();
		numDeathsText.text = string.Format("x {0}", numDeaths);
	}

	public bool HasMoreLifes() {
		return numLifes > 0;
	}

	void UpdateNumLifes() {
		numLifesText.text = string.Format("x {0}", numLifes);
	}

	public void ReviveOneLife() {
		if(numLifes < MAX_NUM_LIFES) {
			numLifes += 1;
		}
		UpdateNumLifes();
		
	}

	public void ReviveAllLifes() {
		numLifes = MAX_NUM_LIFES;
		UpdateNumLifes();
		SecondaryUICamera.GetComponentInChildren<UnityEngine.UI.Text>().text = "Get Ready!";
		UpdateNumDeaths();
	}

	public void TakeOAllLifes() {
		numLifes = 0;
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
		//UICamera.GetComponentInChildren<UnityEngine.UI.Text>().text = "Game Over!";
		StartCoroutine(OpenOutAndShowMenu(2.0f));
	}

	IEnumerator OpenOutAndShowMenu(float wait) {
		yield return new WaitForSeconds(wait);
		Camera.main.GetComponent<ScreenTransitionImageEffect>().OpenOut();
		//TODO call the other menu stuff
		GUIManager.Instance.setGameOverText();
		GUIManager.Instance.SetPause(true);	
	}
}
