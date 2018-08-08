using UnityEngine;
using System.Collections;

public class ProduceStormLight : MonoBehaviour {

	public bool startOnAwake = false;
	public float repeatInterval = 0f;
	public float startDelay = 0f;
	public Transform[] lightningBolts;
	// Use this for initialization
	void Start () {
	   if(startOnAwake && repeatInterval > 0f) {
			InvokeRepeating("MakeStormLight", startDelay, repeatInterval);
		}
	}
	
	// Update is called once per frame
	void Update () {
	  
	}

    //only called if attached a box collider
	void OnTriggerEnter2D(Collider2D other)
	{
		//characterInQuicksand = true; good idea???
		if (other.gameObject.CompareTag("Player"))
		{
			MakeStormLight();
		}

	}

    void MakeStormLight() {
		SpecialEffectsHelper.Instance.ProduceLightning(0.8f);
		ProduceLightning();
		SoundEffectsHelper.Instance.PlayThunderSound();
	}

    public void ProduceLightning() {
		
        if(lightningBolts!=null){
			foreach(Transform t in lightningBolts) {
				t.gameObject.SetActive(true);
				Invoke("hideIt", 0.5f);
			}
			
		}
	}

    void hideIt(){
      if(lightningBolts!=null){
			foreach(Transform t in lightningBolts) {
				t.gameObject.SetActive(false);
			}
			
		}
    }
}
