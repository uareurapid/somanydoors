using UnityEngine;
using System.Collections;
using MoreMountains.CorgiEngine;

namespace SoManyDoors {

	public class ResetablePosition : MonoBehaviour, ResetBehaviourScript {
	
	    private Vector3 startPosition;
		private Quaternion startRotation;
	
		Vector2 velocity;
		Rigidbody2D body;
		// Use this for initialization
		void Start () {
		 startPosition = transform.position;
		 startRotation = transform.rotation;
		 body = gameObject.GetComponent<Rigidbody2D>();
		 if(body!=null) {
			velocity = body.velocity;	
		 }
	
		 LevelManager.Instance.AddResetableBehaviourObject(this);
		}
		
		// Update is called once per frame
		void Update () {
		
		}
	
		public void ResetOriginalBehaviour() {
		 if(transform!=null) {
			transform.position = startPosition;
			transform.rotation = startRotation;
		 }	
		 
	     //reset also the velocity if possible
		 if(body!=null) {
			body.velocity = velocity;		
		 }
	
		}
	}

}
