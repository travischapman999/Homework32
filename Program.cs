public class Program
{
	public static void Main()
	{
		List<int> damageValues = new() { 10, 25, 5, 40, 15 };
		List<int> damageValuesAbove20 = damageValues.Where(d=>d>20).ToList();
		List<int> damageValuesPlus5 = damageValuesAbove20.Select(d => d += 5).ToList();
		foreach(var damage in damageValuesPlus5)
		{
			Console.WriteLine(damage);
		}
	}
}