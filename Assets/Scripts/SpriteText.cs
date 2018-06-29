using System.Collections;
using System.Collections.Generic;
using UnityEngine;

 //adds text on top of a sprite, via a text mesh
 public class SpriteText : MonoBehaviour
 {

	 //public string spriteText = "2";
     void Start()
     {
         var parent = transform.parent;
 
         var parentRenderer = parent.GetComponent<Renderer>();
         var renderer = GetComponent<Renderer>();
         renderer.sortingLayerID = parentRenderer.sortingLayerID;
         renderer.sortingOrder = parentRenderer.sortingOrder + 1;
 
         var spriteTransform = parent.transform;
         //var text = GetComponent<TextMesh>();
         var pos = spriteTransform.position;
         //text.text = string.Format("{0}",spriteText);
     }
 }
