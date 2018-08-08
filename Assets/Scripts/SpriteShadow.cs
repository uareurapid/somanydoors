using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.CorgiEngine;

public class SpriteShadow : MonoBehaviour {

	public Vector2 offset = new Vector2(-3, -3);

	public SpriteRenderer spriteRenderCaster;
	public SpriteRenderer spriteRenderShadow;

	public Transform transformCaster;
	public Transform transformShadow;

	public Material shadowMaterial;
	public Color shadowColor;

	public Vector3 shadowScale = new Vector3(1.8f,2.5f,2f);

	private bool showShadow = true;
	// Use this for initialization
	void Start () {

		showShadow = LevelManager.Instance.showPlayerShadow;
		if(showShadow) {
			transformCaster = transform;
			transformShadow = new GameObject().transform;
			transformShadow.parent = transformCaster;
			transformShadow.gameObject.name = "shadow";
	
			transformShadow.localScale = shadowScale;
	
			//transformShadow.localRotation = Quaternion.identity;
	
			spriteRenderCaster = GetComponent<SpriteRenderer>();
			spriteRenderShadow = transformShadow.gameObject.AddComponent<SpriteRenderer>();
	
			spriteRenderShadow.material = shadowMaterial;
			spriteRenderShadow.color = shadowColor;
			//same layer but always behind the caster
			spriteRenderShadow.sortingLayerName = spriteRenderCaster.sortingLayerName;
			spriteRenderShadow.sortingOrder = spriteRenderCaster.sortingOrder - 1;
		}
		

	}
	
	// Update is called once per frame
	void LateUpdate () {
		if(showShadow) {
			transformShadow.position = new Vector2(transformCaster.position.x + offset.x,
						transformCaster.position.y + offset.y);
			
			spriteRenderShadow.sprite = spriteRenderCaster.sprite;
		}
		
	}
}
