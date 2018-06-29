using UnityEngine;
using System.Collections;
using MoreMountains.CorgiEngine;

namespace SoManyDoors
{
	public class ResetableAnimation : MonoBehaviour, ResetBehaviourScript
	{
		//Resets the initial state of an animation
		public string parameterName = "";
		private Animator animator;
		private bool animationBoolStatus = false;

		public bool isOneShoot = false;

		AnimatorStateInfo currentState;
		// Use this for initialization
		void Start()
		{
			animator = GetComponent<Animator>();
			if (parameterName != "")
			{
				animationBoolStatus = animator.GetBool(parameterName);
				LevelManager.Instance.AddResetableBehaviourObject(this);
			}
			else if (isOneShoot)
			{
				currentState = animator.GetCurrentAnimatorStateInfo(0);
			}
		}

		// Update is called once per frame
		void Update()
		{

		}

		public void ResetOriginalBehaviour()
		{
			if (animator != null && parameterName != "")
			{
				{
					animator.SetBool(parameterName, animationBoolStatus);
				}

			}
		}

		public void ResetOriginalAnimationState(bool enable)
		{

			currentState = animator.GetCurrentAnimatorStateInfo(0);
			//Debug.Log("########## ReactivateAnimation ############");
			animator.Play(currentState.fullPathHash, -1, 0f);
			animator.enabled = enable;
		}

	}

}
