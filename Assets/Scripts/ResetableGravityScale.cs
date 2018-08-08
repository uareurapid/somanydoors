using UnityEngine;
using MoreMountains.CorgiEngine;
using SoManyDoors;

public class ResetableGravityScale : MonoBehaviour,ResetBehaviourScript {

    float initialGravityScale;
	public bool alsoOnBecameInvisible = false;//set back to start pos?
	private bool isVisible;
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

	void OnBecameVisible() {
		isVisible = true;
	}

	void OnBecameInvisible() {
		if(isVisible && alsoOnBecameInvisible) {
			ResetOriginalBehaviour();
		}
		isVisible = false;
	}
}
