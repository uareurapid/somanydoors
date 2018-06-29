using UnityEngine;
using System.Collections;
using MoreMountains.Tools;

namespace SoManyDoors
{
	public class AnimationTrigger : MonoBehaviour, ResetBehaviourScript
	{


		public Animator animator;
		public string paramName = "";
		public bool isBoolean = true;
		public bool isTrigger = false;
		public bool isInt = false;
		public bool isFloat = false;

		//collision init the animation?
		[Header("AnimationTrigger")]
		[Information("Starts an animation on this object", MoreMountains.Tools.InformationAttribute.InformationType.Info, false)]

		public bool activatedByCollision = true;
		public string colliderObjectTag = "Player";
		// Use this for initialization

		public float cooldownInterval = 3f; //time between animations
		private bool isCoolingDown = false;
		void Start()
		{
			if (animator == null)
			{
				animator = GetComponent<Animator>();
			}
			if (animator == null)
			{
				//check children too
				animator = GetComponentInChildren<Animator>();
			}

			DisableAnimation();
		}

		// Update is called once per frame
		void Update()
		{

		}

		void DisableAnimation()
		{
			//TODO get some generic/default values for all types
			if (animator != null && paramName.Length > 0 )
			{
				if (isBoolean)
				{
					animator.SetBool(paramName, false);
				}
				else if (isFloat)
				{
					animator.SetFloat(paramName, 0f);
				}
				else if (isInt)
				{
					animator.SetInteger(paramName, 0);
				}
				else if (isTrigger)
				{
					animator.SetTrigger("name");
				}

				animator.enabled = false;
			}
		}

		public void StartAnimation()
		{
			if (animator != null && paramName.Length > 0 && !isCoolingDown)
			{
				animator.enabled = true;
				isCoolingDown = true;
				StartCoroutine(ReactivateAnimation());

				if (isBoolean)
				{
					Debug.Log("########## START ANIMATION ########");
					animator.SetBool(paramName, true);
				}
				else if (isFloat)
				{
					animator.SetFloat(paramName, 1f);
				}
				else if (isInt)
				{
					animator.SetInteger(paramName, 1);
				}
				else if (isTrigger)
				{
					animator.SetTrigger("name");
				}
			}
		}

		IEnumerator ReactivateAnimation() {
			yield return new WaitForSeconds(cooldownInterval);
			isCoolingDown = false;
		}

		void OnTriggerEnter2D(Collider2D other)
		{
			//characterInQuicksand = true; good idea???
			if (activatedByCollision && other.CompareTag(colliderObjectTag))
			{
				StartAnimation();
			}
		}

		void OnCollisionEnter2D(Collision2D other)
		{
			//characterInQuicksand = true; good idea???
			if (activatedByCollision && other.gameObject.CompareTag(colliderObjectTag))
			{
				StartAnimation();
			}
		}

		//common behaviour
		public void ResetOriginalBehaviour()
		{
			DisableAnimation();
		}
	}
}
