using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.CorgiEngine;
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

			//BAD one??
			if(badDoor) {

				SpecialEffectsHelper.Instance.ShowWrongPathImage();

				//BAD door
				dangerSign.SetActive(true);
				lightningSign.SetActive(true);

				Camera.main.GetComponent<ShakeScript>().StartShaking(0.5f);
				StartCoroutine(HideSkull());
			}

			

			

			
		}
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
