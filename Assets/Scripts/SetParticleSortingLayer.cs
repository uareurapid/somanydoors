using UnityEngine;
using System.Collections;

public class SetParticleSortingLayer : MonoBehaviour
{
	public string sortingLayerName;		// The name of the sorting layer the particles should be set to.
	public int sortingOrder = 10;

	void Start ()
	{
		Renderer rend = GetComponent<ParticleSystem>().GetComponent<Renderer>();
		// Set the sorting layer of the particle system.
		rend.sortingLayerName = sortingLayerName;
		rend.sortingOrder = sortingOrder;
	}
}
