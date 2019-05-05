using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SoManyDoors;
using MoreMountains.CorgiEngine;


public class ResetDestroyBehaviour : MonoBehaviour, ResetBehaviourScript {

	//want this object to be destroyed on new scene
	// Use this for initialization
	void Start () {
		LevelManager.Instance.AddResetableBehaviourObject(this);
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public void ResetOriginalBehaviour() {
		//TODO check the order call, because of start line
		if(gameObject!=null) {
			Destroy(gameObject);
		}
		
	}
}
