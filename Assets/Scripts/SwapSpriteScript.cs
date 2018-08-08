using UnityEngine;
using System.Collections;
using MoreMountains.CorgiEngine;

public class SwapSpriteScript : MonoBehaviour {

	public float swapInterval = 2.0f;
	public Sprite[] sprites;
	private int lastUsedSprite = 0;
	public bool canSwap = true;
	private float lastSwapTime=0;
	public float swapDelay = 0f;
	public float maxSwaps = 0; //0 means forever
	private int numSwaps = 0;

	public float repeatCycleAfterDelay = 0f; //only is max swaps is set

	public bool isController = false; 
	public float controllerSwitchDelay = 0.5f;//only applies if is controller

	public int callControllerAfterTimes = 2; //when to invoke the controller script
	
	// Use this for initialization
	void Start () {
		lastUsedSprite = 0;
		numSwaps = 0;
		lastSwapTime=0;
		if (swapDelay > 0f && !canSwap) {
			Invoke ("AllowSwap", swapDelay);
		}
	}
	
	// Update is called once per frame
	void Update () {
	
		if (canSwap && !GameManager.Instance.Paused) {

			lastSwapTime += Time.deltaTime;

			if( lastSwapTime >= swapInterval ) {
				//time to swap images
				
				IncreaseSpriteIndex();		
				SwapSprites();
				numSwaps +=1;
				lastSwapTime = 0f;

				if(maxSwaps > 0 && numSwaps >= maxSwaps) {
				  canSwap = false;

				//if is controller, swicth it at the same time of the sprite swap
				if (isController && callControllerAfterTimes == numSwaps) {
			
					Invoke("SwitchController",controllerSwitchDelay);
				}
				  //repeat
				  if(repeatCycleAfterDelay > 0f) {
						StartCoroutine(RestartSwapCycle());
				  }
				}
			}
		}
	  

		

	}

	public void ResetNumSwapsDone() {
		numSwaps = 0;
	}
	//swap time
	public void SwapSprites() {
		
		SpriteRenderer renderer = gameObject.GetComponent<SpriteRenderer>();
		if(renderer == null) {
			UnityEngine.UI.Image img = gameObject.GetComponent<UnityEngine.UI.Image>(); 
			img.sprite = sprites[lastUsedSprite];
		}
		else {
			renderer.sprite = sprites[lastUsedSprite];
		}
		
	}

	public void IncreaseSpriteIndex() {
		lastUsedSprite+=1;
		if(lastUsedSprite==sprites.Length) {
			lastUsedSprite = 0;
		}
	}
	
	//call directly
	public void SwapSprites(int index) {
		
		if(index<sprites.Length) {
			SpriteRenderer renderer = gameObject.GetComponent<SpriteRenderer>();
			if (renderer == null)
			{
				UnityEngine.UI.Image img = gameObject.GetComponent<UnityEngine.UI.Image>(); 
				img.sprite = sprites[index];

			}
			else {

				renderer.sprite = sprites[index];
			}
		}
		
		
	}

	void SwitchController() {
		ControllerScript controller = gameObject.GetComponent<ControllerScript>();
		controller.DoAction();
	}

	IEnumerator RestartSwapCycle() {
		yield return new WaitForSeconds(repeatCycleAfterDelay);
		numSwaps = 0;
		canSwap = true;
	}
	
	public bool CanSwap() {
	
	     return canSwap;
	}
	
	public void BlockSwap(bool block) {
		
		canSwap = block;
	}

	public void AllowSwap() {
		
		canSwap = true;
	}
}
