using UnityEngine;
using System.Collections;

public class FadeInOut : MonoBehaviour {

 
 // FadeInOut

	 public Texture2D fadeTexture;
	 public float fadeSpeed = 0.2f;
	 public int drawDepth = -1000;

	 //for fade in alpha is 1.0, for fade out should be 0
	 private float alpha = 1.0f; 
	 private float targetAlpha = 0f; 
	 private float fadeDir = -1f;

	 public bool fadeIn = true;

	 private bool fadeFinished = false;

	private Texture2D previousTexture;
	private float previousFadeSpeed;

	 void Start() {
		previousTexture = fadeTexture;
		previousFadeSpeed = fadeSpeed;

	   if(fadeIn) {
	     alpha = 1.0f;
	     targetAlpha = 0f;
	   }
	   else {
	     alpha = 0f;
	     targetAlpha = 1.0f;
	   }
	 }
	 
	 void OnGUI(){

		 if(!fadeFinished) {
			if(fadeIn) {
				alpha += fadeDir * fadeSpeed * Time.deltaTime;
				if(alpha <=targetAlpha) {
				  fadeFinished = true;
				}
		     }
		     else {
				alpha -= fadeDir * fadeSpeed * Time.deltaTime; 
				if(alpha >=targetAlpha) {
				  fadeFinished = true;
				}
		     }
		     
		 }

		alpha = Mathf.Clamp01(alpha);

		Color c = GUI.color;
		c.a = alpha;
		GUI.color = c;

		GUI.depth = drawDepth;

		GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), fadeTexture);
	     
	 }

	 //call these on level finish
	 public void FadeIn() {
	   fadeIn = true;
	   fadeFinished = false;
	   alpha = 1.0f;
	   targetAlpha = 0f;
	 }

	 public void FadeOut() {
	   fadeIn = false;
	   fadeFinished = false;
	   alpha = 0f;
	   targetAlpha = 1.0f;
	 }
	 
	 
	 public bool HasFadeFinished() {
	  return fadeFinished;
     }

	public void SetNewFadeTexture(Texture2D newTexture, float speed) {
		previousTexture = fadeTexture;
		fadeTexture = newTexture;
		previousFadeSpeed = fadeSpeed;
		fadeSpeed = speed;
	}

	public void ResetFadeTexture() {
		fadeTexture = previousTexture;
		fadeSpeed = previousFadeSpeed;
	}

//	void Start(){
//    FadeIn();
// }
// void Update(){
//     if(levelDone){
//        //all kind of stuff
//        FadeOut(); 
//        Application.LoadLevel(next);
//     }
// }

	
}
