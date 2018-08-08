using UnityEngine;
using System.Collections;
using MoreMountains.CorgiEngine;

public class ShakeScript : MonoBehaviour {


	//public float shakeSpeed = 1.0f; //how fast it shakes
	public float shakeAmount = 0.055f; //how much it shakes
	public bool shake = false;
	public bool fallAfterShake = false;
	public float forHowLong = 0f;

	//by default do not do it on Start
	public float shakeDelay = 0f;
	// Use this for initialization
	void Start () {
	
		if(shakeDelay > 0f) {
			Invoke("StartShaking", shakeDelay);
			if(forHowLong > 0f) {
				Invoke("StopShaking", forHowLong);
			}
		}
	}
	
	// Update is called once per frame
	void Update () {
	  if(shake) {

		// Sets the position to be somewhere inside a circle
		// with radius 5 and the center at zero.

		Vector3 position = new Vector3(transform.position.x,transform.position.y,transform.position.z);
		Vector3 newPosition = Random.insideUnitCircle * shakeAmount;
		transform.position = position + newPosition;

	  }
		
	}
	//starts shaking, but will stop in stopDelay seconds
	public void StartShaking(float stopDelay) {

	  shake = true;
	  Invoke("StopShaking",stopDelay);
	}

	public void StartShaking() {
	  shake = true;
	  if(forHowLong > 0f) {
		 Invoke("StopShaking", forHowLong);
	  }
	}

	public void StopShaking() {

      shake = false;
      if(fallAfterShake) {

			
			FallenTreeScript fall = GetComponent<FallenTreeScript>();
			fall.enabled = true;
			fall.StartFalling();
      }
	}
}
