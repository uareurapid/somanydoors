using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetAnimationOneShoot : MonoBehaviour {

	public Animator anim;
	public float delay;
	public bool callOnStart = false;
	AnimatorStateInfo currentState;
	//int stateName;
	// Use this for initialization
	//float length = 0f;
	void Start () {

		currentState = anim.GetCurrentAnimatorStateInfo(0);
		delay = currentState.length + 0.2f;
		

		if(callOnStart) {
			
			ReactivateAnimation();
		}
		
		//length = currentState.length;



	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public void ReactivateAnimation()
	{
		
		StartCoroutine(DisableIt());
		//Reset Animation on first frame.
		//anim.Play(stateName, 0, 0.0f);
		//anim.speed = 0;
	}

	//disable animator, then can be enabled again by obect activator
	IEnumerator DisableIt() {
		yield return new WaitForSeconds(delay);
		Debug.Log("########## ReactivateAnimation ############");
		anim.Play(currentState.fullPathHash, -1, 0f); //"JumpingMolaAnimation
		anim.enabled = false;
	}
}
