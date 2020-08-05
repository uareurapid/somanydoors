using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.Tools;

public class ElevatorScript : MonoBehaviour {

	private bool isMoving = false;

	private Vector3 initialPosition;

	private bool goingUp = false;

	public GameObject goingUpAnimation;
	public GameObject goingDownAnimation;
	// Use this for initialization
	void Start () {
		initialPosition = transform.position;
	}
	
	// Update is called once per frame
	void Update () {

	Vector3 currentPosition = transform.position;

	if(currentPosition.y > initialPosition.y || currentPosition.y < initialPosition.y) {
		isMoving = true;
	}
	else {
		isMoving = false;
	}

	if(isMoving) {
		//go up
		if(currentPosition.y > initialPosition.y && !goingUp) {
			goingUp = true;
			goingDownAnimation.SetActive(false);
			goingUpAnimation.SetActive(true);
			SwapSpriteScript swap = goingUpAnimation.GetComponent<SwapSpriteScript>();
			if(swap!=null) {
				swap.enabled = true;
				swap.CanSwap();
			}	
					
		}//go down
		else if(currentPosition.y < initialPosition.y && goingUp) {
			goingUp = false;
			goingDownAnimation.SetActive(true);
			goingUpAnimation.SetActive(false);
			SwapSpriteScript swap = goingDownAnimation.GetComponent<SwapSpriteScript>();
			if(swap!=null) {
				swap.enabled = true;
				swap.CanSwap();
			}
		}

	}

	//	Debug.Log("is moving ? " + isMoving);

	initialPosition = currentPosition;	
		
		
	}

	public void StartMovement() {
		PathMovement mov = GetComponent<PathMovement>();
		if(mov!=null) {
			mov.enabled = true;
		}
	}
}
