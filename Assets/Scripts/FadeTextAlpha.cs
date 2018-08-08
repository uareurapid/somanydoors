using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeTextAlpha : MonoBehaviour {


	
	public float fadeSpeed = 1f;
    public bool fadeIn = true;
    public UnityEngine.UI.Text textToFade;
	private float fadeVal = 1.0f;

	public float minimum = 0.0f;
    public float maximum = 1f;
    public float duration = 5.0f;
    private float startTime;
	// Use this for initialization

	private Color textColor;
     
     // Invisible on Awake
     void Start() {
         //sprite.color = new Color(1f,1f,1f,1.0f);
		 startTime = Time.time;
		 textColor = textToFade.color;
     }
     
     // Update is called once per frame
     void Update () {
		
		float t = (Time.time - startTime) / duration;
        textToFade.color = new Color(textColor.r,textColor.g,textColor.b,Mathf.SmoothStep(maximum,minimum, t));

		/*if(fadeVal > 0f) {
			fadeVal -= 0.1f;
			sprite.color = new Color(1f,1f,1f,fadeVal);
		}*/
             
     }
}
