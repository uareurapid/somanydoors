// This code is related to an answer I provided in the Unity forums at:
// http://forum.unity3d.com/threads/circular-fade-in-out-shader.344816/

using UnityEngine;
using System.Collections;
using MoreMountains.CorgiEngine;
using MoreMountains.Tools;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Screen Transition")]
public class ScreenTransitionImageEffect : MonoBehaviour
{
    /// Provides a shader property that is set in the inspector
    /// and a material instantiated from the shader
    public Shader shader;

    [Range(0,1.0f)]
    public float maskValue;
    public Color maskColor = Color.black;
    public Texture2D maskTexture;
    public bool maskInvert;

    private Material m_Material;
    private bool m_maskInvert;

	public float speedFactor = 1.0f;

	public bool startClosed = false;

	private bool isDone = true;

	public GameObject UICameraElements;
  	public GameObject SecondaryUIElements;//get ready message!!!

	private bool isClosing = false;
	private bool isOpening = false;

    Material material
    {
        get
        {
            if (m_Material == null)
            {
                m_Material = new Material(shader);
                m_Material.hideFlags = HideFlags.HideAndDontSave;
            }
            return m_Material;
        }
    }

    void Start()
    {

        // Disable if we don't support image effects
        if (!SystemInfo.supportsImageEffects)
        {
            enabled = false;
            return;
        }

        shader = Shader.Find("Hidden/ScreenTransitionImageEffect");

        // Disable the image effect if the shader can't
        // run on the users graphics card
        if (shader == null || !shader.isSupported)
            enabled = false;
    }

    void OnDisable()
    {
        if (m_Material)
        {
            DestroyImmediate(m_Material);
        }
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (!enabled)
        {
            Graphics.Blit(source, destination);
            return;
        }

        material.SetColor("_MaskColor", maskColor);
        material.SetFloat("_MaskValue", maskValue);
        material.SetTexture("_MainTex", source);
        material.SetTexture("_MaskTex", maskTexture);

        if (material.IsKeywordEnabled("INVERT_MASK") != maskInvert)
        {
            if (maskInvert)
                material.EnableKeyword("INVERT_MASK");
            else
                material.DisableKeyword("INVERT_MASK");
        }

        Graphics.Blit(source, destination, material);
    }


	public void CloseIn(bool playerStillAlive = true) {

		startClosed = false;
		isDone = false;
		isClosing = true;
		isOpening = false;
		maskValue = 0.0f;
		UICameraElements.SetActive(false);
		SecondaryUIElements.SetActive(false);
		//TODO if player still alivel close in on Game Over Message, then open out on the menu
		//StartCoroutine(ResetGameElements());

		
	}

	public void OpenOut() {
		startClosed = true;
		maskValue = 1.0f;
		isClosing = false;
		isOpening = true;
		isDone = false;
		UICameraElements.SetActive(false);
		SecondaryUIElements.SetActive(false);
	}

	/*IEnumerator*/ void ResetGameElements() {
		//yield return new WaitForSeconds(1.0f);
		//only do this when when are closing in, otherwise we see elements going to their original positions
		LevelManager.Instance.ResetAllBehaviours();
		LevelManager.Instance.DestroyAllDestroyables();
	}
	void FixedUpdate() {
		if(!isDone) {
			
			//must open -> OpenOut
			if(startClosed && isOpening) {

				if(maskValue > 0f) {
					maskValue -= 0.55f * Time.fixedDeltaTime * speedFactor;
				}
				else {
					isDone = true;
					UICameraElements.SetActive(true);
					maskValue = 0f;
				}
			}
			//must close -> CloseIn
			else if(isClosing) {
				UICameraElements.SetActive(false);
				if(maskValue < 1f) {
					maskValue += 0.55f * Time.fixedDeltaTime * speedFactor;
				}
				else {
					isDone = true;
					ResetGameElements(); //reset while i´m not seeing them re-positioning on screen
					maskValue = 1f;
					SecondaryUIElements.GetComponentInChildren<UnityEngine.UI.Text>().text = "Get Ready!";
					SecondaryUIElements.SetActive(true);
					if(LevelManager.Instance.isPlayerStillAlive()) {
						LevelManager.Instance.RespawnPlayer();
					}
				}
			}

		}
		
	}

	public bool IsFinishedTransition() {
		return isDone;
	}

	public void ResetUIContainerMovement() {
		if(UICameraElements!=null) {
			PathMovement mov = UICameraElements.GetComponent<PathMovement>();
			if(mov!=null) {
				mov.ResetOriginalBehaviour();
			}
		}
	}
}
