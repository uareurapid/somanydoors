using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SortingLayer : MonoBehaviour {

	Renderer rend;
	public string layerName = "Foreground";
	public int sortingOrder = 0;
	// Use this for initialization
	void Start () {
		rend = GetComponent<SpriteRenderer>();
		if(rend == null) {
			rend = GetComponent<MeshRenderer>();
		}

		if(rend!=null) {
			rend.sortingLayerName = layerName;
			rend.sortingOrder = sortingOrder;
		}
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
