using UnityEngine;
using System.Collections;

public class ShootScript : MonoBehaviour {

     public float speed = 3.0f;

	 private Transform target;

	private bool startMovement = false;
	private bool reachedTarget = false;

	public bool slowDownIfCloser = false;

	public bool disableGravityAfterReachTarget = false;

	public bool flipVerticallyOnTarget = false;

     void Update()
     {
		
         // Movement
         float distance = Vector3.Distance(transform.localPosition, target.position);


		 if(slowDownIfCloser && distance > 1.0f && distance < 5.0f) {
			speed = speed / 2;
			slowDownIfCloser = false; //avoid do it again
		 }

         if (distance > 1.0f && !reachedTarget)
         {
             Vector3 heading = target.position - transform.localPosition;  //use transform.position if you are using world space
             Vector3 direction = heading / distance; // Normalizing
             
             float deltaSpeed = speed * Time.deltaTime;
             transform.Translate(direction.x * deltaSpeed, direction.y * deltaSpeed, direction.z * deltaSpeed);
         }
		 else {

			reachedTarget = true;
			if(disableGravityAfterReachTarget) {
				Rigidbody2D body = GetComponent<Rigidbody2D>();
				if(body!=null) {
					body.gravityScale = 1.0f;
				}
			}
			if(flipVerticallyOnTarget) {
				GetComponent<SpriteRenderer>().flipY = true;
			}
		 }
     }

     public void FireShoot(Transform destination) {
		target = destination;
		startMovement = true;
		reachedTarget = false;
	 }

	public void FireShoot(Transform destination, float velocityFactor) {
		
		speed *= velocityFactor;
		target = destination;
		startMovement = true;
		reachedTarget = false;
	 }
}
