using Timber_and_Stone.Utility;

public class CraftingRecipe
{
	public string uid;

	public CraftableResource resultingResource;

	public float craftingTime;

	public string[] requiredWorkshops;

	public string requiredCrafter;

	public int requiredLevel;

	public Tuple.Pair<int, int>[] requiredResources;

	public int amountCrafted;

	public CraftingRecipe()
	{
		requiredWorkshops = new string[0];
	}
}
