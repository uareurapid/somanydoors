using UnityEngine;
using MoreMountains.CorgiEngine;
using SoManyDoors;

public class ResetableGravityScale : MonoBehaviour,ResetBehaviourScript {

    float initialGravityScale;
	// Use this for initialization
	void Start () {
	  initialGravityScale = GetComponent<Rigidbody2D>().gravityScale;
	  LevelManager.Instance.AddResetableBehaviourObject(this);
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	public void ResetOriginalBehaviour() {
		GetComponent<Rigidbody2D>().gravityScale = initialGravityScale;
	}
}
