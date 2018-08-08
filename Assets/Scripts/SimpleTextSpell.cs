using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleTextSpell : MonoBehaviour {

	//tells a phrase
	public string[] phrase;
	public float delay = 0f;	//before start
	public float interval = 1f; //between phrases
								// Use this for initialization
	public UnityEngine.UI.Text textUI;
	int currentIndex = 0;
	void Start () {

		currentIndex = 0;
		Invoke("StartTelling", delay);
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	void StartTelling() {

		textUI.text = phrase[currentIndex];
		InvokeRepeating("NextPhrase", interval, interval);
		
	}

	void NextPhrase() {

		if(currentIndex < phrase.Length - 1) {
			textUI.text = phrase[++currentIndex];
		}
		else {
			currentIndex = 0;
		}
	}
}
