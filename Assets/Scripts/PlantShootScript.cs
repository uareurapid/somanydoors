using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlantShootScript : MonoBehaviour, ControllerScript {

	public Vector3[] bulletPostions;

	public Transform bulletPrefab;

	public GameObject explosionObject;

	public bool onlyShootIfVisible = true;

	private bool isVisible = false;
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	private Transform InstantiateTransform(Transform prefab, Vector3 position)
	{
		Transform newTransform = Instantiate(
			prefab,
			transform
			) as Transform;

		// Make sure it will be destroyed
		//Destroy(
		//	newTransform.gameObject,
		//	3f
		//	);
		newTransform.localPosition = position;
		return newTransform;
	}

	public void DoAction() {

	 bool canShoot = true;

	 if(onlyShootIfVisible && !isVisible) {

		canShoot = false;
	 }

	 if(canShoot) {
		foreach(Vector3 pos in bulletPostions) {
			Transform newOne = InstantiateTransform(bulletPrefab, pos);
			newOne.GetComponent<SpriteRenderer>().enabled = true;
			explosionObject.GetComponent<Explodable>().Explode();
		}
		//TODO instantiate objects at positions 1,2,3
		//enable the rendererers
		//make explode

	 }
		
		
	}

	void OnBecameVisible() {
		isVisible = true;
	}

	void OnBecameInVisible() {
		isVisible = false;
	}
}
