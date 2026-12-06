using DevilGate.Scripts.Data;
using DevilGate.Scripts.World;

namespace DevilGate.Scripts.Systems;

public static class RunnerMission
{
    public const string Title = "The Missing Runner";
    public const int GoldReward = 25;
    public const int XpReward = 55;

    public static bool Available(RunState run) => run.Echo.Stage == 5;

    public static bool Accept(RunState run) =>
        Advance(run, "guild", RunnerStage.Available, RunnerStage.FindTrader);

    public static bool QuestionTrader(RunState run) =>
        Advance(run, "town", RunnerStage.FindTrader, RunnerStage.FindRunner);

    public static bool MakeAgreement(RunState run, RunnerAgreement agreement)
    {
        if (!IsAgreement(agreement) || !Advance(run, "town", RunnerStage.FindRunner, RunnerStage.Report))
            return false;
        run.Runner.Agreement = agreement;
        return true;
    }

    public static bool Complete(RunState run)
    {
        if (!IsAgreement(run.Runner.Agreement) || !Advance(run, "guild", RunnerStage.Report, RunnerStage.Complete))
            return false;

        run.CarriedGold = (int)Math.Min(int.MaxValue, (long)run.CarriedGold + GoldReward);
        Progression.Award(run.Character, XpReward);
        return true;
    }

    private static bool Advance(RunState run, string location, RunnerStage from, RunnerStage to)
    {
        if (!Available(run) || run.LocationId != location || run.Runner.Stage != from)
            return false;
        run.Runner.Stage = to;
        return true;
    }

    private static bool IsAgreement(RunnerAgreement agreement) =>
        agreement is RunnerAgreement.UnnamedWitness or RunnerAgreement.SealedTestimony;

    public static string? Validate(RunnerQuestState? quest, int echoStage)
    {
        if (quest == null || !Enum.IsDefined(quest.Stage) ||
            (quest.Stage >= RunnerStage.Report ? !IsAgreement(quest.Agreement) : quest.Agreement != RunnerAgreement.None))
            return "Invalid Missing Runner quest state.";
        if (quest.Stage != RunnerStage.Available && echoStage != 5)
            return "The Missing Runner requires a completed Echo contract.";
        return null;
    }

    public static string AgreementSummary(RunState run) => run.Runner.Agreement == RunnerAgreement.UnnamedWitness
        ? "Diane files the drive under an unnamed witness. Mara's name stays off the report."
        : "Diane seals Mara's signed statement with the drive. Mara can ask the guild to unseal it when she is ready.";

    public static string Objective(RunState run) => run.Runner.Stage switch
    {
        RunnerStage.Available => "Speak to Diane at reception about the courier named in the Ashfall archive.",
        RunnerStage.FindTrader => "Ask Ivo at the Town Square filter stall about the missing courier.",
        RunnerStage.FindRunner => "Knock twice at the Town Square service hatch to speak to Mara.",
        RunnerStage.Report => "Bring the Ashfall drive and your agreement with Mara to Diane.",
        _ => "Diane logged the drive. Its departure manifest lists one passenger after Gate Seven was sealed."
    };

    public static (string Text, string Target) Guidance(RunState run)
    {
        var (area, landmark) = run.Runner.Stage switch
        {
            RunnerStage.FindTrader => ("town", MarketLandmark.StallId),
            RunnerStage.FindRunner => ("town", MarketLandmark.HatchId),
            RunnerStage.Complete => ("", ""),
            _ => ("guild", "guild_contact")
        };
        var target = area == "" ? "" : run.LocationId == area ? landmark : run.LocationId == "safehouse"
            ? "outside_door" : WorldRoute.Index(run.LocationId) < WorldRoute.Index(area) ? "route_forward" : "route_back";
        var step = run.Runner.Stage switch
        {
            RunnerStage.Available => "New investigation",
            RunnerStage.FindTrader => "Question Ivo",
            RunnerStage.FindRunner => "Find Mara",
            RunnerStage.Report => "Report to Diane",
            _ => "Complete"
        };
        return (Title + " · " + step + "\n" + Objective(run), target);
    }
}
