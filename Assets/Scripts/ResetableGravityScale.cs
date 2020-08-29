using UnityEngine;
using MoreMountains.CorgiEngine;
using SoManyDoors;

public class ResetableGravityScale : MonoBehaviour,ResetBehaviourScript {

    float initialGravityScale;
	public bool alsoOnBecameInvisible = false;//set back to start pos?
	private bool isVisible;
	// Use this for initialization
	void Start () {
		Rigidbody2D body = GetComponent<Rigidbody2D>();
        if(body!=null)
        {
			initialGravityScale = GetComponent<Rigidbody2D>().gravityScale;
			LevelManager.Instance.AddResetableBehaviourObject(this);
		}
	  
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	public void ResetOriginalBehaviour() {
		Rigidbody2D body = GetComponent<Rigidbody2D>();
		if (body != null)
		{
			GetComponent<Rigidbody2D>().gravityScale = initialGravityScale;
		}
			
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
