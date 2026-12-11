using UnityEngine;

public class FogofWarRender : MonoBehaviour
{
	public RenderTexture renderTarget;

	public Material material;

	private void Start()
	{
		Camera component = GetComponent<Camera>();
		component.clearStencilAfterLightingPass = true;
	}

	private void OnRenderImage(RenderTexture source, RenderTexture dest)
	{
		Graphics.Blit(source, dest, material);
	}
}
