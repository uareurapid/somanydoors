using UnityEngine;
using System.Collections;
using MoreMountains.CorgiEngine;


namespace SoManyDoors
{

	public class VanishingObject : MonoBehaviour, ResetBehaviourScript
	{

		SpriteRenderer rend;
		Collider2D theCollider;
		public int numHits = 1;
		private int hitCount = 0;
		public float delayBeforeVanish = 1.5f;

		public bool alsoReappear = false;
		public float delayBeforeReappear = 1.5f;
		// Use this for initialization

		private Sprite initialSprite;
		void Start()
		{
			rend = GetComponent<SpriteRenderer>();
			initialSprite = rend.sprite; //WORKAROUND BECAUSE OF CRACjED STONES ANIMATION
			theCollider = GetComponent<Collider2D>();
			hitCount = 0;
			LevelManager.Instance.AddResetableBehaviourObject(this);
		}

		// Update is called once per frame
		void Update()
		{

		}

		public void ResetOriginalBehaviour()
		{
			hitCount = 0;
		}

		void OnCollisionEnter2D(Collision2D collision)
		{

			if (collision.gameObject.CompareTag("Player"))
			{

				Debug.Log("COLLIDED WITH PLAYER");
				hitCount += 1;
				if (hitCount == numHits)
				{
					StartCoroutine(StartVanishing());
					if (alsoReappear)
					{
						//reapper after x seconds
						StartCoroutine(Reappear());
					}
				}
			}
		}

		void OnTriggerEnter2D(Collider2D collision)
		{

			if (collision.gameObject.CompareTag("Player"))
			{

				Debug.Log("COLLIDED WITH PLAYER");
				hitCount += 1;
				if (hitCount == numHits)
				{
					StartCoroutine(StartVanishing());
					if (alsoReappear)
					{
						//reapper after x seconds
						StartCoroutine(Reappear());
					}
				}
			}
		}

		IEnumerator Reappear()
		{
			yield return new WaitForSeconds(delayBeforeVanish + delayBeforeReappear);
			rend.enabled = true;
			rend.sprite = initialSprite;
			theCollider.enabled = true;
			ResetOriginalBehaviour();
		}

		IEnumerator StartVanishing()
		{
			yield return new WaitForSeconds(delayBeforeVanish);
			//at this point the player will fall (i can use clouds as platforms)
			rend.enabled = false;
			theCollider.enabled = false;
		}
	}
}