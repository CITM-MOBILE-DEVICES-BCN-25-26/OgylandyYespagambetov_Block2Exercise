using System;

public interface IReward
{
	void Give();
}

public class CoinsReward : IReward
{
	public void Give()
	{
		Console.WriteLine("Giving coins");
	}
}

public class ItemReward : IReward
{
	public void Give()
	{
		Console.WriteLine("Giving item");
	}
}

public class UnlockReward : IReward
{
	public void Give()
	{
		Console.WriteLine("Unlocking content");
	}
}

public class RewardSystem
{
	public void GiveReward(IReward reward)
	{
		reward.Give();
	}
}
