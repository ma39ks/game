namespace Timber_and_Stone.Utility
{

public class Rectangle
{
	public float xMin { get; private set; }

	public float yMin { get; private set; }

	public float xMax { get; private set; }

	public float yMax { get; private set; }

	public float width => xMax - xMin;

	public float height => yMax - yMin;

	public Rectangle(float x, float y, float width, float height)
	{
		if (width < 0f)
		{
			x += width;
			width *= -1f;
		}
		if (height < 0f)
		{
			y += height;
			height *= -1f;
		}
		xMin = x;
		xMax = x + width;
		yMin = y;
		yMax = y + height;
	}
}
}
