using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using MoreMountains.Tools;

namespace MoreMountains.CorgiEngine
{
	/// <summary>
	/// This component allows the definition of a level that can then be accessed and loaded. Used mostly in the level map scene.
	/// </summary>
	public class LevelSelector : MonoBehaviour
	{
		/// the exact name of the target level
	    public string LevelName;
		public bool locked = false;
		public Sprite lockedImage;
		public Sprite unlockedImage;
		private SpriteRenderer levelStatusImage;
		/// <summary>
		/// Loads the level specified in the inspector
		/// </summary>
	    public virtual void GoToLevel()
	    {
			if(!locked) {
				SoundEffectsHelper.Instance.PlayUiSettingsSound();
	        	LevelManager.Instance.GotoLevel(LevelName);
			}
			
	    }

		void Start() {

			levelStatusImage = gameObject.transform.GetChild(0).GetComponent<SpriteRenderer>();
			if(levelStatusImage!=null) {
					if(locked) {
						levelStatusImage.sprite = lockedImage;
					}
					else {
						levelStatusImage.sprite = unlockedImage;
					}
			}
			
		}

		/// <summary>
		/// Restarts the current level
		/// </summary>
	    public virtual void RestartLevel()
		{
			SoundEffectsHelper.Instance.PlayUiSettingsSound();
			// we trigger an unPause event for the GameManager (and potentially other classes)
			MMEventManager.TriggerEvent (new CorgiEngineEvent (CorgiEngineEventTypes.UnPause));
			LoadingSceneManager.LoadScene(LevelName !=null ? LevelName : SceneManager.GetActiveScene().name);
	    }
		
	}
}