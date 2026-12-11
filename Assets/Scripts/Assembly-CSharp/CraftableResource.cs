public class CraftableResource : Resource
{
	public string craftingName;

	public CraftingRecipe[] craftingRecipies;

	public CraftableResource(int id)
		: base(id)
	{
	}
}
