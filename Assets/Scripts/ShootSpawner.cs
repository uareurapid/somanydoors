using UnityEngine;
using System.Collections;

public class ShootSpawner : MonoBehaviour {


	public GameObject shootPrefab;
    public float startDelay;
    public float spawnInterval;
    
    public Vector2 velocityVector = new Vector2(0f,0f);
    
	public Vector3 prefabRotation = new Vector3(0f,0f,0f);

	public Transform shootDestination;
    
    public float velocityFactor = 0f;

    private GameObject shoot;
	private ShootScript shootScript;
	// Use this for initialization
	void Start () {
	  
	  InvokeRepeating("Spawn",startDelay,spawnInterval);
	
	}
	
	
	void Spawn() {
	
		shoot = (GameObject)Instantiate(shootPrefab, transform.position, transform.rotation);
      	shootScript = shoot.GetComponent<ShootScript>();
		shootScript.FireShoot(shootDestination, velocityFactor > 0f ? velocityFactor : 1f);
	}
}
