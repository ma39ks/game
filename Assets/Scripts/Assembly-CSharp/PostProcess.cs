using UnityEngine;

public class PostProcess : MonoBehaviour
{
	public Material PostprocessMaterial;

	private void OnRenderImage(RenderTexture source, RenderTexture dest)
	{
		Graphics.Blit(source, dest, PostprocessMaterial);
	}
}
