using UnityEngine;
using System.Collections;

public class Explodable : MonoBehaviour {

	public float explosionRadius = 15.0f;
	public string explosionLayer = "ExplosionLayer";
	public Transform impactPosition;
	public float explosionForce = 600f;
    
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	public void Explode() {
		Collider2D[] elements = Physics2D.OverlapCircleAll(impactPosition.position, explosionRadius, 1 << LayerMask.NameToLayer(explosionLayer));

		// For each collider...
		foreach (Collider2D en in elements)
		{
			// Check if it has a rigidbody (since there is only one per enemy, on the parent).
			Rigidbody2D rb = en.GetComponentInParent<Rigidbody2D>();
			//for some reason only detects the hero object and the standing platform
			//so i need to get the rigibody on the parent (Player object)
			if (rb != null)
			{
				rb.freezeRotation = true;
				en.transform.parent = null;
				Vector3 bombPosition = impactPosition.position;
				ExplosionForce.AddExplosionForce(rb, explosionForce, bombPosition, explosionRadius);
				if(rb.gravityScale == 0.0f) {
					rb.gravityScale = 1.0f;
				}
				//this is the impact one, will not be affected by the explosion in the same manrer
				if (en.CompareTag("Impactable") && en.isActiveAndEnabled)
				{
					//just make it fall
					StartCoroutine(MakeFall(rb,1f));
				}

			}

		}
	}

	IEnumerator MakeFall(Rigidbody2D body, float delay) {
		yield return new WaitForSeconds(delay);
		if(body!=null) {
			body.gravityScale = 1f;
		}
	}

}
