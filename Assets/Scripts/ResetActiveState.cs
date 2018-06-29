using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.CorgiEngine;

namespace SoManyDoors
{

	public class ResetActiveState : MonoBehaviour, ResetBehaviourScript
	{
		public bool initiallyActive = true;

		// Use this for initialization
		void Start()
		{
			LevelManager.Instance.AddResetableBehaviourObject(this);
		}

		// Update is called once per frame
		void Update()
		{

		}

		public void ResetOriginalBehaviour()
		{
			gameObject.SetActive(initiallyActive);
		}
	}

}
