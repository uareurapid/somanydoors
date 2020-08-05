using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.CorgiEngine;
using MoreMountains.Tools;
using SoManyDoors;

public class Door : MonoBehaviour {

	public int doorNumber = 1;
	public int targetDoorNumber = -1; //-1 means no target
	public bool isStartDoor = false;
	public bool isFinalDoor = false;

	public GameObject dangerSign; //skull
	public GameObject lightningSign;//thunder
	public GameObject numberSign;//number

	private Sprite originalSprite;
	public Sprite openDoorSprite;
	public GameObject portal;
	public float showSignDuration = 1.3f; //for how long
	public float showPortalDuration = 2.5f; //for how long
	public bool isLastBeforeFinal = false;//last door before reaching the final one?
	// Use this for initialization
	void Start () {
		
		originalSprite = GetComponent<SpriteRenderer>().sprite;
		//always get the correct door number from the door itself
		UnityEngine.UI.Text num = GetComponentInChildren<UnityEngine.UI.Text>();
		if(num!=null) {
			if(isStartDoor) {
				num.text = "";
			}
			else if(isFinalDoor) {
				num.text = "";
			}
			else {
				num.text = string.Format("{0}",doorNumber);
			}
		}
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	//TODO hide the door number
	//Show the danger sign and the skull
	//hide the danger sign when hidding the skull
	void OnTriggerEnter2D(Collider2D col) {
		if(col.gameObject.CompareTag("Player")) {

			if(numberSign!=null) {
				numberSign.SetActive(false);
				StartCoroutine(ShowNumberAgain(showSignDuration+0.4f));
			}

			Teleporter tel = GetComponentInChildren<Teleporter>();

			bool badDoor = (dangerSign != null && lightningSign != null);
			if(tel.Destination!=null) {

				if(badDoor) {
					SoundEffectsHelper.Instance.PlayOpenBadDoorSound();
				}
				else {
					if(portal!=null) {
						portal.SetActive(true);
						StartCoroutine(HidePortal());
					}
					SoundEffectsHelper.Instance.PlayOpenGoodDoorSound();
				}
				OpenDoor();	
			}
			// Do the same for the start door, 
			else if(isStartDoor || isFinalDoor) {

				if (isFinalDoor)
				{
					SoundEffectsHelper.Instance.PlaySuccessSound();
				}
				if(portal!=null) {
					portal.SetActive(true);
					StartCoroutine(HidePortal());
				}

				
			}
			//else if(isFinalDoor) {
			//	SoundEffectsHelper.Instance.PlaySuccessSound();
			//	if(portal!=null) {
			//		portal.SetActive(true);
			//		StartCoroutine(HidePortal());
				
			//	}
			//}

			//BAD one??
			if (badDoor)
			{

				//BAD door
				dangerSign.SetActive(true);
				lightningSign.SetActive(true);
				Camera.main.GetComponent<ShakeScript>().StartShaking(0.5f);

				HealthManager.Instance.incrementWrongPathCounter();
				int numRemainingTries = HealthManager.Instance.getRemainingNumWrongPaths();

				Debug.Log("SHOULD KILL? REMAINING: " + numRemainingTries);
                
				if(numRemainingTries <= 0) {

					Debug.Log("############## NO MORE WRONG PATHS MUST KILL IT");
					
					Character character = col.GetComponent<Character>();
					if (character != null)
					{
						Debug.Log("OK KILL PLAYER NOW " + numRemainingTries);
						LevelManager.Instance.KillPlayer(character);
					}
					else Debug.Log("FUCK ME");
				}
				else {
					if(numRemainingTries <= 2) {
						SoundEffectsHelper.Instance.PlayDangerAlarmSound();
					}
					SpecialEffectsHelper.Instance.ShowWrongPathImage(numRemainingTries);
					StartCoroutine(HideSkull());
				}
				
				
				
				
			}

			if(isLastBeforeFinal) {

				GameObject obj= GameObject.FindGameObjectWithTag("NiceText");
				if(gameObject!=null) {
					obj.GetComponent<EnlargeShrinkScript>().percentage = 10f;//reduce programatically
					UnityEngine.UI.Image image = obj.GetComponent<UnityEngine.UI.Image>();
					image.enabled = true;
					PathMovement path = obj.GetComponent<PathMovement>();
					if(path!=null) {
						path.enabled = true;
					}
					StartCoroutine(HideNiceText(image));
				}
				
			}
			
		}
	}

	IEnumerator HideNiceText(UnityEngine.UI.Image image) {
		yield return new WaitForSeconds(2f);
		image.enabled = false;
	}

	IEnumerator HidePortal() {
		yield return new WaitForSeconds(showPortalDuration);
		portal.SetActive(false);
	}

	void OpenDoor() {
		GetComponent<SpriteRenderer>().sprite = openDoorSprite;
		Invoke("CloseDoor", 1.5f);
	}

	void CloseDoor() {
		GetComponent<SpriteRenderer>().sprite = originalSprite;
	}
	IEnumerator HideSkull() {
		yield return new WaitForSeconds(showSignDuration);
		if(dangerSign!=null && lightningSign!=null) {
			dangerSign.SetActive(false);
			lightningSign.SetActive(false);

			ResetablePosition pos = dangerSign.GetComponent<ResetablePosition>();
			if(pos != null) {
				pos.ResetOriginalBehaviour();
			}
		}
	}

	IEnumerator ShowNumberAgain(float wait)
	{
		yield return new WaitForSeconds(wait);
		if(numberSign!=null) {
			numberSign.SetActive(true);
		}
	}

}
