using System.Collections;
using System.Collections.Generic;
using UnityEngine;

 
public class FadeSpriteAlpha : MonoBehaviour {
 
    public float fadeSpeed = 1f;
    public bool fadeIn = true;
    private SpriteRenderer sprite;
	private float fadeVal = 1.0f;

	public float minimum = 0.0f;
    public float maximum = 1f;
    public float duration = 5.0f;
    private float startTime;
     // Use this for initialization
     
     // Invisible on Awake
     void Start() {
		 sprite = GetComponent<SpriteRenderer>();
         //sprite.color = new Color(1f,1f,1f,1.0f);
		 startTime = Time.time;
     }
     
     // Update is called once per frame
     void Update () {
		
		float t = (Time.time - startTime) / duration;
        sprite.color = new Color(1f,1f,1f,Mathf.SmoothStep(maximum,minimum, t));

		/*if(fadeVal > 0f) {
			fadeVal -= 0.1f;
			sprite.color = new Color(1f,1f,1f,fadeVal);
		}*/
             
     }
 }