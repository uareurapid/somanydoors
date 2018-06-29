using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.Tools;

public class LoadingAnimation : MonoBehaviour {

	//just load the dots text

	public float delay =  0f;
	public Sprite replacerSprite;

	private int numDots = 0;
	// Use this for initialization
	void Start () {

		Invoke("EnableAnimation", delay);
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	void EnableAnimation() {
		GetComponent<SwapSpriteScript>().canSwap = false;
		GetComponent<SwapSpriteScript>().enabled = false;
		GetComponent<UnityEngine.UI.Image>().sprite = replacerSprite;
		GetComponent<PathMovement>().enabled = true;
		GetComponent<AutoRotate>().enabled = true;

		InvokeRepeating("MakeDust", 0f, 0.5f);
	}

	void MakeDust() {
		
		SpecialEffectsHelper.Instance.PlayTouchGroundEffect( ((RectTransform) transform ).anchoredPosition );
	}
}
