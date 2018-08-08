using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CenterObjectOnCamera : MonoBehaviour {

	// Use this for initialization
	void Start () {

	  RectTransform rect = GetComponent<RectTransform>();
		Debug.Log("RECT IS " + rect);
      transform.position = Camera.main.ScreenToWorldPoint( new Vector3(Screen.width/2 - 100f, Screen.height/2, Camera.main.nearClipPlane) );
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
