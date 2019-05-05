using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace SoManyDoors
{
	public class SpawnerScript : MonoBehaviour
	{
		public float spawnTime = 5f;        // The amount of time between each spawn.
		public float spawnDelay = 2f;       // The amount of time before spawning starts.

		public float initialSpawnTime = 5f;     // for the reste operation
		public float initialSpawnDelay = 2f;

		public List<GameObject> enemies;        // Array of enemy prefabs.

		public bool canAcceptAdditions = false; //can i add new prefabs to the array?
												//the parent of the spawned child
		public Transform spawnedParent;

		public string spawnedSortingLayer = "";
		public int spawnedSortingOrder = 0;

		//a reference Object, to spawn at the same location, or calculated!
		public Transform spawnReferencePoint;
		//the distance in y to the referece point
		public float yDistanceToReferencePoint = 0;

		public Texture2D[] thumbnails;

		public bool canSpawn = false;

		public bool spawnOnlyIfVisible = false;
		public bool spawnOnlyIfInVisible = false;

		//start spawning right away?
		public bool spawnAtStart = true;

		//add a specific z index to the spawned
		public float zIndex = 0f;

		public bool isClockSpawner = false;
		public bool isHealthSpawner = false;

		//max number of times that i can increase the spawning (NOT the spawned) velocity
		public int maxSpawningSpeedIncreaseTimes = 4;
		//counter for above
		private int spawnIncreaseSpeedCounter = 0;

		//index of the next thumbnail
		private int nextThumbnail = -1;
		//how many can i spawn at the same time
		public int maxSpawnsSameTime = 1;
		public int minSpawnsSameTime = 1;

		//margin regarding the transform position
		public int marginUp = 5;
		public int marginDown = 15;
		public int marginLeft = 10;
		public int marginRight = 10;

		public int maxSpawns = 20;//if 0 means no limit

		public int maxSpawnsInScene = 20;//max i can have "live" in scene

		//shoudl the
		public bool cameraFollowSpawned = false;

		GUISkin skin;

		//aux var
		private bool spawnOnHold = false;

		public bool affectedByIncreaseFactor = true;

		//for the movement
		public float increaseSpeedFactor = 1.5f;

		private float initialSpeedFactor = 1f;
		//how much faster to spawn
		public float increaseSpawningFactor = 1.5f;
		private float initialSpawningFactor = 1f;

		SpecialEffectsHelper sfx;

		SpriteRenderer theSprite;

		private Vector3 initialPosition;

		private int numSpawns = 0;

		void Start()
		{

			GameObject scripts = GameObject.FindGameObjectWithTag("Scripts");
			if (scripts != null)
			{
				sfx = scripts.GetComponent<SpecialEffectsHelper>();
				//gameController = scripts.GetComponent<GameController>();
			}
			//save initial position
			initialPosition = transform.position;
			theSprite = GetComponent<SpriteRenderer>();
			spawnIncreaseSpeedCounter = 0;
			numSpawns = 0;
			if (spawnAtStart)
			{
				EnableSpawn();
			}
			//else call this manually from somewhere

		}

		void Awake()
		{


		}


		//check if we need to follow something
		void CheckCameraFollow(Transform target)
		{
			//make the camera follow this new jelly
			/*if(cameraFollowSpawned) {
				GameObject camera = GameObject.FindGameObjectWithTag("MainCamera");
				if(camera!=null) {
				  SmoothFollow2D scriptFollow = camera.GetComponent<SmoothFollow2D>();
				  if(scriptFollow!=null && scriptFollow.enabled) {
					scriptFollow.target = target;
				  }
				}
			}*/
		}

		//called from controller to level up difficulty
		public void IncreaseSpawningDifficulty()
		{

			if (affectedByIncreaseFactor)
			{

				//always increase speed of movement for spawned
				IncreaseSpawnedVelocity();
				//only increase max times
				if (spawnIncreaseSpeedCounter <= maxSpawningSpeedIncreaseTimes)
				{
					DecreaseSpawningInterval();
					spawnIncreaseSpeedCounter += 1;
				}
			}

		}

		public void DecreaseSpawningInterval()
		{
			initialSpawningFactor += increaseSpawningFactor;
			CancelInvoke("Spawn");
			spawnTime -= initialSpawningFactor;
			if (spawnTime < 0)
			{
				spawnTime = 0.125f;//cannot be less than this
			}
			//start invoking at new rate
			InvokeRepeating("Spawn", spawnDelay, spawnTime);//TODo, has to be larger than 0
		}

		public void IncreaseSpawnedVelocity()
		{
			initialSpeedFactor += increaseSpeedFactor;

			//increase also the velocity of the existing ones
			Spawned[] existingOnes = GameObject.FindObjectsOfType<Spawned>();
			foreach (Spawned spawnedOne in existingOnes)
			{
				/*MoveScript moveScript = spawnedOne.gameObject.GetComponent<MoveScript>();
				if(moveScript!=null) {
				   moveScript.IncreaseSpeedByFactor(initialSpeedFactor);
				}*/
			}

		}

		//then call EnableSpawn(), with the new rate
		public void ResetSpawningValues()
		{

			initialSpeedFactor = 1f;

			spawnTime = initialSpawnTime;
			spawnDelay = initialSpawnDelay;

			//also reset the spawned movement velocity
			foreach (GameObject obj in enemies)
			{
				/*MoveScript move = obj.GetComponent<MoveScript>();
				if(move!=null) {
				  move.ResetInitialSpeedValues();
				}*/
			}

		}

		//adds a new item available to sapwn, to the collection
		public void AddNewGameObjectToSpawnList(GameObject newSpawned)
		{

			//first thing is avoid any sapwning while the operation occurs
			canSpawn = false;
			//add new one to the list
			enemies.Add(newSpawned);
			//replace the old list by the new one
			//enemies = list.ToArray();
			//allow spawning again
			canSpawn = true;
		}


		public void Spawn()
		{
			//if(theSprite!=null) {
			//	 theSprite.enabled = true;
			//}

			//check also if controller action is not stopped
			//stop spawining if we are stopped
			if (canSpawn)
			{ //controller.SpawnAllowed() check the number of jellies

				if(maxSpawns > 0 && numSpawns >= maxSpawns) {

					DisableSpawn();
					return;
				}

				//just exit if there are too many spawneds in scene
				if (reachedMaxSpawnsInScene())
				{
					return;
				}//cannot have more than one pickup of the same type in scene
				 //and if is time attack mode i do not spawn clocks or medicals

				numSpawns += 1;
				//if i have 2 different values, get a random between
				if (minSpawnsSameTime < maxSpawnsSameTime)
				{
					numSpawns = Random.Range(minSpawnsSameTime, maxSpawnsSameTime + 1);
				}

				for (int i = 0; i < numSpawns; i++)
				{

					int spawnedIndex = 0;
					if (enemies.Count > 1)
					{
						spawnedIndex = Random.Range(0, enemies.Count);
					}
					initialPosition = transform.position;
					Vector3 newPosition = initialPosition;
					bool applyMarginX = false;
					bool applyMarginY = false;

					if (marginLeft > 0f || marginRight > 0f)
					{
						float randomX = Random.Range(initialPosition.x - marginLeft, initialPosition.x + marginRight);
						newPosition.x = randomX;
						applyMarginX = true;
					}

					if (marginUp > 0f || marginDown > 0f)
					{
						float randomY = Random.Range(initialPosition.y + marginDown, initialPosition.y - marginUp);
						newPosition.y = randomY;
						applyMarginY = true;
					}

					//use the spawner location
					if (!applyMarginX)
					{
						newPosition.x = transform.position.x;
					}

					if (!applyMarginY)
					{
						newPosition.y = transform.position.y;
					}


					if (zIndex != 0f)
					{
						newPosition.z = zIndex;
					}
					else {
						newPosition.z = transform.position.z;
					}

					/*if(!isClockSpawner && !isHealthSpawner) {
					  transform.position = newPosition;
					}

					if(sfx!=null) {
					  //sfx.PlaySpawnEffect(newPosition);
					}*/

					//the spawned object will have the same rotation of the spawner object itself
					GameObject nextSpawned = (GameObject)Instantiate(enemies[spawnedIndex], newPosition, enemies[spawnedIndex].transform.rotation);

					//assign specific sorting order and layer
					SpriteRenderer sprite = nextSpawned.GetComponent<SpriteRenderer>();
					if(sprite!=null && spawnedSortingLayer!="") {
						sprite.sortingLayerName = spawnedSortingLayer;
						sprite.sortingOrder = spawnedSortingOrder;
					}
					if (spawnedParent != null)
					{
						nextSpawned.transform.parent = spawnedParent;
					}

					//add to the global counter
					//gameController.IncreaseNumberOfSpawnedInScene();



				}

				//	if(theSprite!=null) {
				//   theSprite.enabled = false;
				// }

				/*if( (gameController.GetNumberOfSpawnedInScene() >= maxSpawns) && maxSpawns > 0) {
					canSpawn = false;
					CancelInvoke("Spawn");
				}*/



			}//end if canSpawn



		}

		//how many are out there?
		bool reachedMaxSpawnsInScene()
		{
			return false;// gameController.GetNumberOfSpawnedInScene() >= maxSpawnsInScene;
		}

		void Update()
		{

			/*		if( (gameController.GetNumberOfSpawnedInScene() >= maxSpawns) && maxSpawns > 0) {
				  canSpawn = false;
				  CancelInvoke("Spawn");
			}*/

		}


		void OnBecameVisible()
		{
			if(spawnOnlyIfVisible) {
				EnableSpawn();
			}
			else if(spawnOnlyIfInVisible) {
				DisableSpawn();
			}
			
			
		}

		void OnBecameInvisible()
		{
			if(spawnOnlyIfVisible) {
				DisableSpawn();
			}
			else if(spawnOnlyIfInVisible) {
				EnableSpawn();
			}
		}

		public void PutSpawnOnHold(bool hold)
		{
			spawnOnHold = hold;
			canSpawn = !hold;
			if (canSpawn && !spawnOnHold)
			{
				Spawn();
			}
		}

		public void ResetSpawnCounter() {
			numSpawns = 0;
		}

		public bool IsSpawningOnHold()
		{
			return spawnOnHold;
		}

		public void EnableSpawn()
		{
			canSpawn = true;

			numSpawns = 0;

			InvokeRepeating("Spawn", spawnDelay, spawnTime);
		}

		public void DisableSpawn()
		{
			canSpawn = false;
			CancelInvoke("Spawn");
		}


		//alows spawning again
		public void UnlockSpawning()
		{

			if (spawnOnHold)
			{
				PutSpawnOnHold(false);
			}

		}
	}
}
