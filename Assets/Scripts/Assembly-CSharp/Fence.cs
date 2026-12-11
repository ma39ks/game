using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using UnityEngine;

public class Fence : MonoBehaviour, IBlockData
{
	public IBlock block;

	public int rotation;

	public bool post;

	public bool rail;

	public void SetProperRotation()
	{
		post = false;
		rail = false;
		if (rotation == 0)
		{
			rotation = Random.Range(1, 361);
		}
		int num = 0;
		BlockProperties properties = block.relative(1, 0, 0).properties;
		BlockProperties properties2 = block.relative(0, 0, 1).properties;
		BlockProperties properties3 = block.relative(-1, 0, 0).properties;
		BlockProperties properties4 = block.relative(0, 0, -1).properties;
		bool flag = !properties2.isTransparent() || properties2 is BlockFence;
		bool flag2 = !properties.isTransparent() || properties is BlockFence;
		bool flag3 = !properties4.isTransparent() || properties4 is BlockFence;
		if (!properties3.isTransparent() || properties3 is BlockFence)
		{
			num += 2;
		}
		if (flag)
		{
			num += 4;
		}
		if (flag2)
		{
			num += 8;
		}
		if (flag3)
		{
			num += 16;
		}
		switch (num)
		{
		case 10:
		{
			Fence meta = block.relative(-1, 0, 0).getMeta<Fence>();
			if (meta == null || !meta.post)
			{
				post = true;
				break;
			}
			rail = true;
			rotation = 0;
			break;
		}
		case 20:
		{
			Fence meta = block.relative(0, 0, -1).getMeta<Fence>();
			if (meta == null || !meta.post)
			{
				post = true;
				break;
			}
			rail = true;
			rotation = 90;
			break;
		}
		default:
			post = true;
			break;
		}
		if (post)
		{
			RenderPost();
		}
		if (rail)
		{
			RenderRail();
		}
		Vector3 eulerAngles = base.transform.eulerAngles;
		eulerAngles.y = rotation;
		base.transform.eulerAngles = eulerAngles;
	}

	public void RenderPost()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.enabled = false;
		}
		componentsInChildren = base.transform.Find("Post").GetComponentsInChildren<Renderer>();
		Renderer[] array2 = componentsInChildren;
		foreach (Renderer renderer2 in array2)
		{
			renderer2.enabled = true;
		}
		while (rotation == 90 || rotation == 180 || rotation == 270)
		{
			rotation = Random.Range(1, 360);
		}
	}

	public void RenderRail()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.enabled = false;
		}
		int num = 0;
		num = ((rotation != 0) ? (block.coordinate.block.z % 4) : (block.coordinate.block.x % 4));
		if (num == 0 || num == 1)
		{
			componentsInChildren = base.transform.Find("Rail1").GetComponentsInChildren<Renderer>();
			Renderer[] array2 = componentsInChildren;
			foreach (Renderer renderer2 in array2)
			{
				renderer2.enabled = true;
			}
		}
		else
		{
			componentsInChildren = base.transform.Find("Rail2").GetComponentsInChildren<Renderer>();
			Renderer[] array3 = componentsInChildren;
			foreach (Renderer renderer3 in array3)
			{
				renderer3.enabled = true;
			}
		}
	}

	public void ShowFence1()
	{
		Renderer[] componentsInChildren = base.transform.Find("FENCE01").GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.enabled = true;
		}
	}

	public void ShowFence3(int angle)
	{
		rotation = angle;
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.enabled = false;
		}
		componentsInChildren = base.transform.Find("FENCE03").GetComponentsInChildren<Renderer>();
		Renderer[] array2 = componentsInChildren;
		foreach (Renderer renderer2 in array2)
		{
			renderer2.enabled = true;
		}
	}

	public void ShowFence4()
	{
		Renderer[] componentsInChildren = base.transform.Find("FENCE04").GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.enabled = true;
		}
	}

	public void ShowFence()
	{
		SetProperRotation();
	}
}
