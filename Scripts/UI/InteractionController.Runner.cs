using Godot;
using DevilGate.Scripts.Data;
using DevilGate.Scripts.Systems;

namespace DevilGate.Scripts;

public partial class InteractionController
{
    public void ShowRunnerContract()
    {
        var run = GameSession.Instance!.CurrentRun!;
        var body = run.Runner.Stage switch
        {
            RunnerStage.Available => "Diane has matched the relay log to a dispatch slip. A guild courier named Mara carried a sealed Ashfall drive out of Gate Seven. Nobody has seen her since.\n\n‘Ivo sells filters in Town Square. He used to replace Mara’s masks. Ask him where she went.’",
            RunnerStage.Report => "Diane turns the drive over in her hands. Its seal is intact. She asks what Mara agreed to put on the record.",
            RunnerStage.Complete => RunnerMission.AgreementSummary(run) + "\n\n" + RunnerMission.Objective(run),
            _ => RunnerMission.Objective(run)
        };
        var reward = run.Runner.Stage == RunnerStage.Complete ? "Reward collected" : "Reward";
        var panel = CreatePanel(RunnerMission.Title, body + $"\n\n{reward} · {RunnerMission.GoldReward} gold and {RunnerMission.XpReward} XP");
        panel.SetPortrait("res://Assets/Portraits/NPCs/diane.png");
        if (run.Runner.Stage == RunnerStage.Available)
            panel.AddButton("Ask Ivo about Mara", () => ResolveRunnerAction(RunnerMission.Accept(run), ShowRunnerContract));
        if (run.Runner.Stage == RunnerStage.Report)
            panel.AddButton("Give Diane the Ashfall drive", () => ResolveRunnerAction(RunnerMission.Complete(run), ShowRunnerContract));
        OpenPanel(panel);
    }

    public void ShowMarketTrader()
    {
        var run = GameSession.Instance!.CurrentRun!;
        var body = run.Runner.Stage switch
        {
            RunnerStage.FindTrader => "Ivo stops sorting filter cartridges when you mention Mara.\n\n‘A woman with a Guild inspector’s badge showed me a sketch of your face this morning. She wanted to know if you’d asked about Gate Seven.’\n\nHe checks the path behind you. ‘Mara’s inside the service hatch across the path. Knock twice. Tell her her filter’s ready.’",
            RunnerStage.FindRunner => "‘Across the path. Two knocks. Tell her her filter’s ready.’",
            RunnerStage.Report or RunnerStage.Complete => "Ivo closes an empty filter case. ‘Mara’s gone. I’ll keep her spare cartridge here in case she comes back.’",
            _ => "Rows of replacement cartridges click in the wind. Ivo, the filter trader, is trimming a seal to fit a child’s mask."
        };
        var panel = CreatePanel("Ivo · Filter trader", body);
        if (run.Runner.Stage == RunnerStage.FindTrader)
            panel.AddButton("Follow Ivo’s lead", () => ResolveRunnerAction(RunnerMission.QuestionTrader(run), ShowMarketTrader));
        OpenPanel(panel);
    }

    public void ShowMarketHatch()
    {
        var run = GameSession.Instance!.CurrentRun!;
        var body = run.Runner.Stage switch
        {
            RunnerStage.FindRunner => "Two knocks. At Ivo’s words, Mara opens the hatch a crack. She has the sealed drive tucked into her coat.\n\n‘Someone edited the Gate Seven manifests. This is the copy I took before they changed it. I’m leaving with Ivo’s next filter delivery. I’ll give you the drive if I get to decide what happens to my name.’\n\nShe offers two terms. You can carry the drive alone and keep her name out of the report, or take a signed statement for Diane to seal until Mara chooses to release it.",
            RunnerStage.Report => "Mara has left with the filter delivery. You have the sealed Ashfall drive. Take it to Diane at guild reception.",
            RunnerStage.Complete => "The service hatch is locked. A fresh filter cartridge sits beside the latch.",
            _ => "The service hatch is shut. A faded stencil reads FILTER MAINTENANCE."
        };
        var panel = CreatePanel("Town Square · Service hatch", body);
        if (run.Runner.Stage == RunnerStage.FindRunner)
        {
            panel.AddButton("Keep Mara’s name out of the report", () =>
                ResolveRunnerAction(RunnerMission.MakeAgreement(run, RunnerAgreement.UnnamedWitness), ShowMarketHatch));
            panel.AddButton("Carry Mara’s signed statement under seal", () =>
                ResolveRunnerAction(RunnerMission.MakeAgreement(run, RunnerAgreement.SealedTestimony), ShowMarketHatch));
        }
        OpenPanel(panel);
    }

    private void ResolveRunnerAction(bool advanced, Action reopen)
    {
        if (!advanced) return;
        GameSession.Instance!.EmitChanged();
        CloseTopPanel();
        reopen();
    }
}
