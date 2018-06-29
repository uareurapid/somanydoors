using UnityEngine;
using System.Collections;

public class Score : MonoBehaviour
{
	public int score = 0;					// The player's score.


	private PlayerControl playerControl;	// Reference to the player control script.
	private int previousScore = 0;			// The score in the previous frame.

	public float intervalBeforeLook4Player = 2f; //only after the spawn occurs

	void Awake ()
	{
		Invoke("FindScore", intervalBeforeLook4Player);
		
	}

	void FindScore() {
		// Setting up the reference.
		playerControl = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerControl>();
	}

	void Update ()
	{
        if(playerControl!=null) {
			// Set the score text.
			GetComponent<GUIText>().text = "Score: " + score;
	
			// If the score has changed...
			if(previousScore != score)
				// ... play a taunt.
				playerControl.StartCoroutine(playerControl.Taunt());
	
			// Set the previous score to this frame's score.
			previousScore = score;
		}
		
	}

}
