using DevilGate.Scripts.World;
using Godot;

namespace DevilGate.Scripts.World;

/// <summary>
/// Click-to-move character. Uses NavigationAgent2D for paths; movement is
/// continuous (no turns, no movement rolls). One pending interaction at a
/// time: walking to an approach point fires its action on arrival.
/// </summary>
public partial class PlayerController : CharacterBody2D
{
    public bool TrackPosition { get; set; } = true;
    public const float Speed = 175f;

    private NavigationAgent2D _agent = null!;
    private PlayerToken _token = null!;
    private Label _nameLabel = null!;

    private Action? _pendingAction;
    private Vector2 _lastPosition;
    private float _stuckTimer, _stepTime;
    private bool _ordered;
    private Vector2 _moveTarget;
    private int _repathAttempts;
    private float _repathCooldown;
    /// <summary>False until the area's navmesh bake finishes; moves queue until then.</summary>
    public bool NavigationReady { get; set; } = true;
    /// <summary>True while a move or interaction approach is pending/queued.</summary>
    public bool HasMoveOrder => _ordered || _hasQueuedMove;
    private bool _hasQueuedMove;
    private Vector2 _queuedTarget;
    private Action? _queuedAction;
    public event Action? MovementFailed;

    public override void _Ready()
    {
        _agent = GetNode<NavigationAgent2D>("NavigationAgent2D");
        _token = GetNode<PlayerToken>("Token");
        _nameLabel = GetNode<Label>("NameLabel");
        _agent.PathDesiredDistance = 4f;
        _agent.TargetDesiredDistance = 5f;
        _agent.Radius = 10f;
        _agent.SimplifyPath = false;
        _lastPosition = GlobalPosition;
    }

    public void Configure(string displayName, Color color)
    {
        _token.Modulate = color;
        _nameLabel.Text = displayName;
        _nameLabel.Modulate = color.Lightened(0.35f);
    }

    /// <summary>Plain move command; replaces any pending interaction.</summary>
    public void MoveTo(Vector2 target)
    {
        if (!NavigationReady) { _queuedTarget = target; _queuedAction = null; _hasQueuedMove = true; return; }
        _pendingAction = null;
        _ordered = true; _stuckTimer = 0; _repathAttempts = 0; _repathCooldown = 0;
        _moveTarget = target;
        _agent.TargetPosition = target;
    }

    /// <summary>Walk to an approach point, then run the action once on arrival.</summary>
    public void MoveToAndAct(Vector2 approachPoint, Action onArrive)
    {
        if (!NavigationReady) { _queuedTarget = approachPoint; _queuedAction = onArrive; _hasQueuedMove = true; return; }
        _ordered = true; _stuckTimer = 0; _repathAttempts = 0; _repathCooldown = 0;
        _moveTarget = approachPoint;
        _pendingAction = onArrive;
        _agent.TargetPosition = approachPoint;
    }

    /// <summary>Cancel pending interaction/movement and stop in place.</summary>
    public void CancelPending()
    {
        _pendingAction = null;
        _hasQueuedMove = false;
        Stop();
    }

    /// <summary>Stop moving immediately (also used before opening modals).</summary>
    public void Stop()
    {
        _pendingAction = null;
        _hasQueuedMove = false;
        _ordered = false;
        _agent.TargetPosition = GlobalPosition;
        Velocity = Vector2.Zero;
    }

    /// <summary>Write the current position back into the run state (for saves).</summary>
    public void WritePositionToRun()
    {
        if (!TrackPosition) return;
        var run = GameSession.Instance?.CurrentRun;
        if (run == null) return;
        if (Mathf.Abs(run.PositionX - GlobalPosition.X) > .1f || Mathf.Abs(run.PositionY - GlobalPosition.Y) > .1f) GameSession.Instance?.MarkUnsaved();
        run.PositionX = GlobalPosition.X;
        run.PositionY = GlobalPosition.Y;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!NavigationReady) return;
        if (_hasQueuedMove)
        {
            _hasQueuedMove = false;
            var target = _queuedTarget; var action = _queuedAction; _queuedAction = null;
            if (action != null) MoveToAndAct(target, action); else MoveTo(target);
        }
        if (_agent.IsNavigationFinished())
        {
            // A freshly baked navmesh can leave the agent latched "finished"
            // with an empty path; nudge the target to force a re-query. Retries
            // are spaced so a slow map sync isn't exhausted in a few frames.
            if (_ordered && GlobalPosition.DistanceTo(_agent.TargetPosition) > SafehouseLayout.InteractionRange * 1.6f)
            {
                if (_repathAttempts < 12)
                {
                    _repathCooldown -= (float)delta;
                    if (_repathCooldown <= 0)
                    {
                        _repathAttempts++;
                        _repathCooldown = 0.12f;
                        var target = _moveTarget;
                        Velocity = Vector2.Zero;
                        _agent.TargetPosition = GlobalPosition;
                        _agent.TargetPosition = target;
                    }
                    return;
                }
                MovementFailed?.Invoke();
            }
            _ordered = false;
            Velocity = Vector2.Zero;
            MoveAndSlide();
            if (_pendingAction != null)
            {
                var distToTarget = GlobalPosition.DistanceTo(_agent.TargetPosition);
                var action = _pendingAction;
                _pendingAction = null;
                if (distToTarget <= SafehouseLayout.InteractionRange * 1.6f)
                {
                    action.Invoke();
                }
            }
            if (Velocity == Vector2.Zero)
            {
                WritePositionToRun();
            }
            return;
        }

        var next = _agent.GetNextPathPosition();
        var to = next - GlobalPosition;
        if (to.LengthSquared() > 1f)
        {
            Velocity = Velocity.MoveToward(to.Normalized() * Mathf.Min(Speed, Mathf.Max(40, GlobalPosition.DistanceTo(_agent.TargetPosition) * 6)), (float)delta * 1300);
        }
        else
        {
            Velocity = Vector2.Zero;
        }
        MoveAndSlide();
        if (GetRealVelocity().Length() > 30)
        {
            _stepTime += (float)delta;
            if (_stepTime > .48f) { _stepTime = 0; Systems.GameAudio.Instance?.Cue("step"); }
        }

        // Stuck watchdog: if we barely moved for a while, give up the path.
        if (GlobalPosition.DistanceTo(_lastPosition) < 0.6f)
        {
            _stuckTimer += (float)delta;
            if (_stuckTimer > 0.9f)
            {
                _stuckTimer = 0f;
                Stop();
                MovementFailed?.Invoke();
            }
        }
        else
        {
            _stuckTimer = 0f;
        }
        _lastPosition = GlobalPosition;
    }

    public override void _Notification(int what)
    {
        if (what == NotificationApplicationFocusOut && _agent != null) Stop();
    }

    public override void _ExitTree()
    {
        WritePositionToRun();
    }
}
