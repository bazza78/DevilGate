namespace DevilGate.Scripts.Data;

public enum RunnerStage { Available, FindTrader, FindRunner, Report, Complete }
public enum RunnerAgreement { None, UnnamedWitness, SealedTestimony }

public sealed class RunnerQuestState
{
    public RunnerStage Stage { get; set; }
    public RunnerAgreement Agreement { get; set; }

    public RunnerQuestState Clone() => (RunnerQuestState)MemberwiseClone();
}
