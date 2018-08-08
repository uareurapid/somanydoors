using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackAndForthScript : MonoBehaviour {

	public bool flip = true;
	public Vector2 speed = new Vector2(0,0);
	public Vector2 direction = new Vector2(0,0);
	public int distance = 100;
	private Rigidbody2D body;
	private Vector3 startPosition;
	private Vector2 movement;

	private bool isChangingDirection = false;
	// Use this for initialization
	void Start () {
		body = GetComponent<Rigidbody2D>();
		startPosition =  Camera.main.WorldToScreenPoint (transform.position);
	}
	
	// Update is called once per frame
	void Update () {
		Vector3 currentPosition =  Camera.main.WorldToScreenPoint (transform.position);
		if(Mathf.Abs(currentPosition.y - startPosition.y) >= distance) {
			isChangingDirection = true;
			ChangeDirection();
		}
	}


	void ChangeDirection(){
		
		direction *= -1;
		if(flip) {
			GetComponent<SpriteRenderer>().flipY = !GetComponent<SpriteRenderer>().flipY;
		}
		startPosition = Camera.main.WorldToScreenPoint (transform.position);
		isChangingDirection = false;
	}

	void FixedUpdate()
	{
		//movement = speed * direction of the movement
		movement = new Vector2(speed.x * direction.x, speed.y * direction.y);
		if(!isChangingDirection) {
			body.velocity = movement;
		}
		else {
			//no movement while chaning direction
			body.velocity = Vector2.zero;
		}
		
		
	}
}
