using System;

public class MatchData
{
	public int Score { get; set; }
	public int EnemiesKilled { get; set; }
	public int TimePlayedInSeconds { get; set; }
}

public class PerformanceCalculator
{
	public float CalculatePerformance(MatchData matchData)
	{
		return matchData.Score / (float)(matchData.TimePlayedInSeconds + 1);
	}
}

public class MatchSummaryTextBuilder
{
	public string BuildSummaryText(MatchData matchData, PerformanceCalculator performanceCalculator)
	{
		float performance = performanceCalculator.CalculatePerformance(matchData);

		return $"Score: {matchData.Score} | Kills: {matchData.EnemiesKilled} | Performance: {performance}";
	}
}

public interface IMatchExporter
{
	void Export(MatchData matchData);
}

public class JsonMatchExporter : IMatchExporter
{
	public void Export(MatchData matchData)
	{
		Console.WriteLine("Exporting match summary to JSON...");
	}
}

public class XmlMatchExporter : IMatchExporter
{
	public void Export(MatchData matchData)
	{
		Console.WriteLine("Exporting match summary to XML...");
	}
}
