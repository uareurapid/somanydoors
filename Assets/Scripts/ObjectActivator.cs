using UnityEngine;
using System.Collections;
using MoreMountains.CorgiEngine;
using MoreMountains.Tools;

public class ObjectActivator : MonoBehaviour {

    public GameObject[] objectsToActivate;
	public bool onlyStartMovement = false;
	public bool onlyActivate = false;
	public bool enableEnemyScript =  false;
	public bool enableCollider2D =  false;
	public bool enableGravityScale =  false;

	public bool isNextLevelActivator = false;

	public bool makeExplode = false;

    //make fire if there is a gun in children
	public bool isBossActivator = false;
	public bool activateGun = false;

	public bool enableImmediatellyAfterDelay = false;

	public float delay = 0f;


	public bool onlyEnableAnimation = false;

	//the collider object tag we are listening for 
	public string colliderObjectTag = "Player";
	// Use this for initialization
	void Start () {
		if(enableImmediatellyAfterDelay && delay > 0f) {
			Invoke("PrepareEnterActions", delay);
		}
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void PerformExitActions() {

	}


	void PerformEnterActions()
	{
	  foreach(GameObject obj in objectsToActivate) {

            if(obj!=null) {

              /*if(onlyStartMovement) {
                PathMovement mov = obj.GetComponent<PathMovement>();
                if(mov!=null) {
                  //mov.stopMovement = false;
                }
              }

              if(enableEnemyScript) {
				//GiveDamageToPlayer obst =obj.GetComponent<GiveDamageToPlayer>();
                //if(obst!=null) {
                //  obst.enabled = true;
                } 
              }

			  if(enableCollider2D) {
               Collider2D col =obj.GetComponent<Collider2D>();
               if(col!=null) {	
                 col.enabled = true;
               }
              }*/

			  if(onlyActivate) {
                obj.SetActive(true);
              }

              if(enableGravityScale) {
                Rigidbody2D body = obj.GetComponent<Rigidbody2D>();
                if(body!=null) {
                  body.gravityScale = 1f;
					Debug.Log("ENABLE gravity scale: make door fall");
                }
              }

			 if(makeExplode) {
				//Explodable explodable =	obj.GetComponent<Explodable>();
				/*if (explodable != null) {
						explodable.Explode();
				}
				else {
					//normal blow away
					
					GameObject scripts = GameObject.FindGameObjectWithTag("Scripts");
					Vector3 targetPos = obj.transform.position;
					SpecialEffectsHelper sfx = scripts.GetComponent<SpecialEffectsHelper>();
					SoundEffectsHelper sounds = scripts.GetComponent<SoundEffectsHelper>();
					Vector3 targetPos1 = new Vector3(targetPos.x - 1f, targetPos.y + 1f, targetPos.z);
					Vector3 targetPos2 = new Vector3(targetPos.x + 1f, targetPos.y - 1f, targetPos.z);
					sounds.PlayLargeExplosionSound();
					sfx.InstantiateExplosionTransform(targetPos);
					sounds.PlayLargeExplosionSound();
					sfx.InstantiateExplosionTransform(targetPos1);
					sounds.PlayLargeExplosionSound();
					sfx.InstantiateExplosionTransform(targetPos2);

					//destroy or just make inactive the target?
					if(obj.GetComponent<AutoReactivateScript>()==null) {

						Destroy(obj);
					}
					else {
						//only inactivate
						obj.SetActive(false);
					}
					
			
				}*/
			 }

			 //make fire
			 if(isBossActivator || activateGun) {
				
			   //another gun but not on boss children (cause we need to animate separate (red buttons for instance)
				PathedProjectileSpawner gun = isBossActivator ? obj.GetComponentInChildren<PathedProjectileSpawner>() : obj.GetComponent<PathedProjectileSpawner>();
				if(gun!=null) {
					//gun.canFire = true;
				}
			 }
            

			 if(onlyEnableAnimation) {
				Animator anim = obj.GetComponent<Animator>();
				ResetAnimationOneShoot resetAnimation = obj.GetComponent<ResetAnimationOneShoot>();
				//play on enable
				anim.enabled = true;
				//reset it after it finishes
				if(resetAnimation!=null) {
					resetAnimation.ReactivateAnimation();
				}
				
			 }


		    }//end if !=null


          }//end foreach
	}
    
    IEnumerator DoPauseBeforeAction() {
		yield return new WaitForSeconds(delay);
		PerformEnterActions();
	}

	void PrepareEnterActions() {


		if(delay > 0f) {
			//make a delay first
			StartCoroutine(DoPauseBeforeAction());
		}
		else {
			//do immediately
			PerformEnterActions();
		}

		/*if(isNextLevelActivator && onlyActivate && objectsToActivate.Length==2) {
			if(GameController.Instance.CanActivateNextLevelDoor()) {
				GameObject obj = objectsToActivate[0];
				obj.SetActive(true);	
			}
			else {
				//object 1 -> question mark , enable as well 
				GameObject obj = objectsToActivate[1];
				obj.SetActive(true);
			}

			return;
		}*/

	    /*if(GetComponent<SwitchAnimation>()!=null) {
	      GetComponent<SwitchAnimation>().Activate();
	    }*/

		
	}

	void OnTriggerEnter2D(Collider2D other) {
        if(other.gameObject.CompareTag(colliderObjectTag)) {
			PrepareEnterActions();
        }

    }

	void OnCollisionEnter2D(Collision2D other) {
        if(other.gameObject.CompareTag(colliderObjectTag)) {
			PrepareEnterActions();
        }
    }
}
