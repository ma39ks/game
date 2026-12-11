using UnityEngine;

public class GenericDesignation : ADesignation
{
	public eDesignType designType;

	public int tile;

	public Material matBuild;

	public Material matMine;

	public Material matFarm;

	public Material matStock;

	public Material matShop;

	public Material matRoad;

	public Material matHall;

	private void Start()
	{
		if (designType == eDesignType.BUILD)
		{
			base.GetComponent<Renderer>().material = matBuild;
		}
		else if (designType == eDesignType.MINE)
		{
			base.GetComponent<Renderer>().material = matMine;
		}
		else if (designType == eDesignType.ROAD)
		{
			base.GetComponent<Renderer>().material = matRoad;
		}
		else if (designType == eDesignType.CHOP)
		{
			base.GetComponent<Renderer>().material = matShop;
			base.transform.GetComponent<BoxCollider>().size = new Vector3(0.2f, 10f, 0.2f);
		}
	}
}
