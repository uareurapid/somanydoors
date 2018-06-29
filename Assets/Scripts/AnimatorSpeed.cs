using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour {

	private Animator anim;
	public float speed = 1.0f;
	// Use this for initialization
	void Start () {
		anim = GetComponent<Animator>();
		anim.speed = speed;
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
