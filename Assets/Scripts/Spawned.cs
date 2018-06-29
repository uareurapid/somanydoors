using UnityEngine;
using System.Collections;

namespace SoManyDoors
{
	public class Spawned : MonoBehaviour
	{

		//how many can exist at the same time in scene?
		//public int maxSpawnsInScene = 15;

		private bool isVisible = false;

		public bool autoDestroyIfInvisible = false;
		public float autoDestroyIfIvisibleInterval = 5f;
		//TODO no colission com a linha nao considerar se não está no ecran!

		float lastInvisibleTime = 0f;
		private bool startCountdown = false;

		public float autoDestroyInterval = 0f;

		// Use this for initialization
		void Start()
		{
			if(autoDestroyInterval > 0f) {
				Invoke("DestroyMe", autoDestroyInterval);
			}
		}

		// Update is called once per frame
		void Update()
		{

			//if invisible for more than 5 seconds destroy it
			if (autoDestroyIfInvisible && !isVisible && startCountdown)
			{
				lastInvisibleTime += Time.deltaTime;
				if (lastInvisibleTime > autoDestroyIfIvisibleInterval)
				{
					Destroy(gameObject);
				}
			}

			// 6 - Make sure we are not outside the camera bounds (player leaving scene)
			var dist = (transform.position - Camera.main.transform.position).z;

			var leftBorder = Camera.main.ViewportToWorldPoint(
				new Vector3(0, 0, dist)
				).x;

			var rightBorder = Camera.main.ViewportToWorldPoint(
				new Vector3(1, 0, dist)
				).x;

			var topBorder = Camera.main.ViewportToWorldPoint(
				new Vector3(0, 0, dist)
				).y;

			var bottomBorder = Camera.main.ViewportToWorldPoint(
				new Vector3(0, 1, dist)
				).y;

			transform.position = new Vector3(
				Mathf.Clamp(transform.position.x, leftBorder, rightBorder),
				Mathf.Clamp(transform.position.y, topBorder, bottomBorder),
				transform.position.z
				);

		}

		void OnBecameVisible()
		{
			if (isVisible)
			{
				return; //UNITY BUG
			}

			isVisible = true;
			startCountdown = false;
			lastInvisibleTime = 0f; //reset time

		}

		//TODO; IS NOT TURNING BACK ANYMORE
		void OnBecameInvisible()
		{

			if (!isVisible)
			{
				return;
			}

			isVisible = false;
			startCountdown = true;
			lastInvisibleTime = 0f;//reset time

		}

		public bool IsSpawnedVisible()
		{
			return isVisible;
		}

		public void DestroyMe() {
			Destroy(gameObject);
		}
	}

}
