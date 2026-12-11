public class Trade
{
	public bool playerSell;

	public Resource resource;

	public int amount;

	public int value;

	public Trade(bool playerSelling, Resource resource, int amount, int value)
	{
		playerSell = playerSelling;
		this.resource = resource;
		this.amount = amount;
		this.value = value;
	}
}
