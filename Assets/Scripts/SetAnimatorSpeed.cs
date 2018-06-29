using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetAnimatorSpeed : MonoBehaviour {

	public float speed = 1.0f;

	// Use this for initialization
	void Start () {
		GetComponent<Animator>().speed = speed;
	}

	/*void Start () {
		GetComponent<Animator>().speed = speed;
	}*/
	
	// Update is called once per frame
	void Update () {
		
	}
}
