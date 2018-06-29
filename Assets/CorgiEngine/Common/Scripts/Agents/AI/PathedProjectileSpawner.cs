using UnityEngine;
using System.Collections;
using MoreMountains.Tools;

namespace MoreMountains.CorgiEngine
{	
	/// <summary>
	/// Spawns pathed projectiles
	/// </summary>
	[AddComponentMenu("Corgi Engine/Character/AI/Pathed Projectile Spawner")] 
	public class PathedProjectileSpawner : MonoBehaviour 
	{
		[Information("A GameObject with this component will spawn projectiles at the specified fire rate.",MoreMountains.Tools.InformationAttribute.InformationType.Info,false)]
		/// the pathed projectile's destination
		public Transform Destination;
		/// the projectiles to spawn
		public PathedProjectile Projectile;
		/// the effect to instantiate at each spawn
		public GameObject SpawnEffect;
		/// the speed of the projectiles
		public float Speed;
		/// the frequency of the spawns
		public float FireRate;

		public AudioClip spawnSound = null;
		
		protected float _nextShotInSeconds;

	    /// <summary>
	    /// Initialization
	    /// </summary>
	    protected virtual void Start () 
		{
			_nextShotInSeconds=FireRate;
		}

	    /// <summary>
	    /// Every frame, we check if we need to instantiate a new projectile
	    /// </summary>
	    protected virtual void Update () 
		{
			//do not instantiate if time has not come, teh game is paused or the player is beeing respawned
			if((_nextShotInSeconds -= Time.deltaTime)>0  || GameManager.Instance.Paused || HealthManager.Instance.isCurrentlyDying())
				return;
				
			_nextShotInSeconds = FireRate;
			var projectile = (PathedProjectile) Instantiate(Projectile, transform.position,transform.rotation);
			projectile.Initialize(Destination,Speed);
			
			if (SpawnEffect!=null)
			{
				SoundEffectsHelper.Instance.PlayCannonShootSound();
				Instantiate(SpawnEffect,transform.position,transform.rotation);
			}

			if(spawnSound!=null) {
				SoundEffectsHelper.Instance.MakeSound(spawnSound);
			}
		}

		/// <summary>
		/// Debug mode
		/// </summary>
		public virtual void OnDrawGizmos()
		{
			if (Destination==null)
				return;
			
			Gizmos.color=Color.red;
			Gizmos.DrawLine(transform.position,Destination.position);
		}
	}
}