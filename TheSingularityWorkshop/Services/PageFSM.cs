using System;
using TheSingularityWorkshop.FSM_API;
using HubKernel = TheSingularityWorkshop.SingularityHub.SingularityHub;

namespace TheSingularityWorkshop.Services
{
    /// <summary>
    /// The outermost FSM for the Workshop web experience.
    /// Blazor is presentation only. FSM_API owns progression and the Hub owns the
    /// application heartbeat boundary, including the nested Living GUI/physics groups.
    /// </summary>
    public sealed class PageFSM : IDisposable
    {
        public const string ProcessingGroup = "PageFSM";
        public const string Initializing = "PAGE_INITIALIZING";
        public const string FirstContactFirstLabel = "FIRST_CONTACT_FIRST_LABEL";
        public const string FirstContactTransition = "FIRST_CONTACT_TRANSITION";
        public const string FirstContactSecondLabel = "FIRST_CONTACT_SECOND_LABEL";
        public const string Gateway = "GATEWAY";
        public const string GatewayExit = "GATEWAY_EXIT";
        public const string LivingGuiIgnition = "LIVING_GUI_IGNITION";
        public const string LivingGuiPopulating = "LIVING_GUI_POPULATING";
        public const string MonikerReveal = "MONIKER_REVEAL";
        public const string Gravity = "GRAVITY";
        public const string LivingGuiDissipating = "LIVING_GUI_DISSIPATING";
        public const string NavigationArrival = "NAVIGATION_ARRIVAL";
        public const string Running = "RUNNING";
        public const string ShutdownState = "SHUTDOWN";

        public static readonly TimeSpan DefaultMonikerPresentationDuration = TimeSpan.FromSeconds(3);
        private const long GravityReleaseTicks = 1;
        private long MonikerPresentationTicks => Math.Max(1, (long)Math.Round(MonikerPresentationDuration.TotalMilliseconds / 33.0));

        private readonly FSMHandle _handle;
        private readonly LivingGuiFsm _livingGuiRuntime;
        private readonly HubKernel _hub;
        private readonly string _processingGroup;
        private readonly string _gravityProcessingGroup;
        private readonly object _lifecycleGate = new();
        private bool _disposed;

        public PageStateContext Context { get; }
        public HubKernel Hub => _hub;
        public string CurrentState => _handle.CurrentState;
        public bool IsValid => _handle.IsValid;
        public bool LivingGuiIsValid => _livingGuiRuntime.IsValid;
        public string LivingGuiState => _livingGuiRuntime.CurrentState;
        public string InstanceProcessingGroup => _processingGroup;
        public string LivingGuiProcessingGroup => _livingGuiRuntime.ProcessingGroup;
        public string LivingGuiRootGrowthProcessingGroup => _livingGuiRuntime.RootGrowthProcessingGroup;
        public string LivingGuiSeedFlightProcessingGroup => _livingGuiRuntime.SeedFlightProcessingGroup;
        public string LivingGuiSeedScalingProcessingGroup => _livingGuiRuntime.SeedScalingProcessingGroup;
        public string LivingGuiMatureGrowthProcessingGroup => _livingGuiRuntime.MatureGrowthProcessingGroup;
        public string LivingGuiReproductionProcessingGroup => _livingGuiRuntime.ReproductionProcessingGroup;
        public string LivingGuiParentRecoveryProcessingGroup => _livingGuiRuntime.ParentRecoveryProcessingGroup;
        public string LivingGuiActivePhase => _livingGuiRuntime.ActivePhase;
        public IReadOnlyList<LivingGuiOrganismFsm> Organisms => _livingGuiRuntime.Organisms;
        public string GravityProcessingGroup => _gravityProcessingGroup;
        public TimeSpan MonikerPresentationDuration { get; }
        public event Action<string>? StateChanged;
        public event Action? LivingGuiChanged;

        /// <summary>
        /// Immutable point-in-time view of the authoritative PageFSM/Living GUI runtime.
        /// This is observation only; it does not transfer lifecycle or scheduling ownership.
        /// </summary>
        public sealed record RuntimeObservation(
            string PageState,
            string LivingGuiState,
            string LivingGuiActivePhase,
            bool PageFsmIsValid,
            bool LivingGuiIsValid,
            long TotalTicks,
            long StateTicks,
            int PopulationCount,
            int AvailablePopulationSlots,
            bool LivingGuiFrozen,
            bool EnterRequested,
            bool LivingGuiPopulated,
            bool MonikerReady,
            bool GravityReleased,
            bool LivingGuiFallen,
            bool NavigationReady);

        /// <summary>Captures runtime state without exposing mutable context collections.</summary>
        public RuntimeObservation ObserveRuntime() => new(
            CurrentState,
            LivingGuiState,
            LivingGuiActivePhase,
            IsValid,
            LivingGuiIsValid,
            Context.TotalTicks,
            Context.StateTicks,
            Context.LivingNodes.Count,
            Context.AvailablePopulationSlots,
            Context.LivingGuiFrozen,
            Context.EnterRequested,
            Context.LivingGuiPopulated,
            Context.MonikerReady,
            Context.GravityReleased,
            Context.LivingGuiFallen,
            Context.NavigationReady);

        public sealed class Behavior
        {
            public Action<PageStateContext>? OnInitialization { get; init; }
            public Action<PageStateContext>? OnGateway { get; init; }
            public Action<PageStateContext>? OnGatewayExit { get; init; }
            public Action<PageStateContext>? OnLivingGuiIgnition { get; init; }
            public Action<PageStateContext>? OnLivingGuiPopulating { get; init; }
            public Action<PageStateContext>? OnMonikerReveal { get; init; }
            public Action<PageStateContext>? OnGravity { get; init; }
            public Action<PageStateContext>? OnLivingGuiDissipating { get; init; }
            public Action<PageStateContext>? OnNavigationArrival { get; init; }
            public Action<PageStateContext>? OnRunning { get; init; }
            public Action<PageStateContext>? OnShutdown { get; init; }
        }

        public PageFSM(object? singularityHub = null, Behavior? behavior = null, TimeSpan? monikerPresentationDuration = null)
        {
            Context = new PageStateContext(singularityHub);
            _hub = singularityHub as HubKernel ?? new HubKernel();
            MonikerPresentationDuration = monikerPresentationDuration ?? TimeSpan.FromSeconds(WorkshopPresentationProfile.Current.MonikerDurationSeconds);
            if (MonikerPresentationDuration < TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(monikerPresentationDuration));

            _processingGroup = $"{ProcessingGroup}:{Guid.NewGuid():N}";
            _gravityProcessingGroup = $"Gravity:{Guid.NewGuid():N}";

            FsmApiCompat.Create.CreateProcessingGroup(_processingGroup);
            FsmApiCompat.Create.CreateProcessingGroup(_gravityProcessingGroup);

            _hub
                .RegisterProcessGroup(_processingGroup)
                .RegisterProcessGroup(_gravityProcessingGroup, _processingGroup);

            FsmApiCompat.Create.CreateFiniteStateMachine("PageFSM", -1, _processingGroup)
                .State(Initializing, Enter(behavior?.OnInitialization), Tick, null)
                .State(FirstContactFirstLabel, Enter(null), Tick, null)
                .State(FirstContactTransition, Enter(null), Tick, null)
                .State(FirstContactSecondLabel, Enter(null), Tick, null)
                .State(Gateway, Enter(behavior?.OnGateway), Tick, null)
                .State(GatewayExit, Enter(behavior?.OnGatewayExit), Tick, null)
                .State(LivingGuiIgnition, Enter(c =>
                {
                    c.BeginLivingGui();
                    behavior?.OnLivingGuiIgnition?.Invoke(c);
                }), Tick, null)
                .State(LivingGuiPopulating, Enter(behavior?.OnLivingGuiPopulating), Tick, null)
                .State(MonikerReveal, Enter(c =>
                {
                    // Freeze the Living GUI's process group by leaving Populating.
                    // Initialize the Moniker now, inside LivingGui and behind its
                    // actors; the next state transfers the heartbeat to Gravity.
                    c.MonikerPresentationStartTick = c.TotalTicks;
                    c.MonikerReady = true;
                    behavior?.OnMonikerReveal?.Invoke(c);
                }), Tick, null)
                .State(Gravity, Enter(c =>
                {
                    // LivingGuiFsm is no longer stepped. Only Gravity advances,
                    // carrying the frozen actors away and exposing the Moniker.
                    c.GravityReleased = false;
                    c.LivingGuiFallen = false;
                    c.FreezeLivingGui();
                    behavior?.OnGravity?.Invoke(c);
                }), Tick, null)
                .State(LivingGuiDissipating, Enter(behavior?.OnLivingGuiDissipating), Tick, null)
                .State(NavigationArrival, Enter(behavior?.OnNavigationArrival), Tick, null)
                .State(Running, Enter(behavior?.OnRunning), Tick, null)
                .State(ShutdownState, Enter(behavior?.OnShutdown), Tick, null)
                .WithInitialState(Initializing)
                .Transition(Initializing, FirstContactFirstLabel, c => true)
                .Transition(FirstContactFirstLabel, FirstContactTransition, c => ((PageStateContext)c).StateTicks >= 45)
                .Transition(FirstContactTransition, FirstContactSecondLabel, c => ((PageStateContext)c).StateTicks >= 45)
                .Transition(FirstContactSecondLabel, Gateway, c => ((PageStateContext)c).StateTicks >= 45)
                .Transition(Gateway, GatewayExit, c => ((PageStateContext)c).EnterRequested)
                .Transition(GatewayExit, LivingGuiIgnition, c => ((PageStateContext)c).StateTicks >= 1)
                .Transition(LivingGuiIgnition, LivingGuiPopulating, c => ((PageStateContext)c).StateTicks >= 1)
                .Transition(LivingGuiPopulating, MonikerReveal, c =>
                {
                    var context = (PageStateContext)c;
                    return context.LivingGuiPopulated &&
                           context.LivingNodes.Count >= PageStateContext.PopulationObservationThreshold &&
                           context.PopulationCompletedTick >= 0 &&
                           context.TotalTicks > context.PopulationCompletedTick;
                })
                .Transition(MonikerReveal, Gravity, c => ((PageStateContext)c).StateTicks >= GravityReleaseTicks)
                .Transition(Gravity, LivingGuiDissipating, c => ((PageStateContext)c).LivingGuiFallen)
                .Transition(LivingGuiDissipating, NavigationArrival, c =>
                {
                    var context = (PageStateContext)c;
                    return context.NavigationReady ||
                           (context.LivingGuiFallen &&
                            context.MonikerPresentationStartTick >= 0 &&
                            context.TotalTicks - context.MonikerPresentationStartTick >= MonikerPresentationTicks);
                })
                .Transition(NavigationArrival, Running, c => ((PageStateContext)c).StateTicks >= 1)
                .BuildDefinition();

            _handle = FsmApiCompat.Create.CreateInstance("PageFSM", Context, _processingGroup);
            _livingGuiRuntime = new LivingGuiFsm(_hub, Context, _processingGroup);
            _livingGuiRuntime.PopulationChanged += HandleLivingGuiChanged;

            FsmApiCompat.Create.CreateFiniteStateMachine("GravityFSM", -1, _gravityProcessingGroup)
                .State("Falling", onEnter: null, onUpdate: _ => Context.AdvanceGravity(), onExit: null)
                .WithInitialState("Falling")
                .BuildDefinition();

            FsmApiCompat.Create.CreateInstance("GravityFSM", Context, _gravityProcessingGroup);

            Update();
        }

        private static Action<IStateContext> Enter(Action<PageStateContext>? behavior)
        {
            return c =>
            {
                var context = (PageStateContext)c;
                context.ResetStateClock();
                behavior?.Invoke(context);
            };
        }

        private void Tick(IStateContext stateContext)
        {
            var context = (PageStateContext)stateContext;
            var stateBeforeTick = _handle.CurrentState;

            context.TotalTicks++;
            context.StateTicks++;

            if (stateBeforeTick == LivingGuiPopulating &&
                !context.LivingGuiFrozen)
            {
                _livingGuiRuntime.Update();
            }
            else if (stateBeforeTick == Gravity &&
                     !context.LivingGuiFallen)
            {
                _hub.UpdateProcessGroup(_gravityProcessingGroup);
            }

            StateChanged?.Invoke(stateBeforeTick);
        }

        /// <summary>Whether the visitor can skip only the first-contact presentation and proceed to the Gateway.</summary>
        public bool CanSkipFirstContact => !Context.EnterRequested && (CurrentState is FirstContactFirstLabel or FirstContactTransition or FirstContactSecondLabel);

        /// <summary>Whether the visitor can replay first contact without restarting the active runtime.</summary>
        public bool CanReplayFirstContact => CurrentState == Gateway && !Context.EnterRequested;

        /// <summary>
        /// Skips the statement/question presentation and enters the existing Gateway state.
        /// This does not request Workshop entry or initialize the Living GUI.
        /// </summary>
        public bool SkipFirstContact()
        {
            lock (_lifecycleGate)
            {
                if (_disposed || !CanSkipFirstContact)
                    return false;

                _handle.TransitionTo(Gateway);
                Update();
                return CurrentState == Gateway;
            }
        }

        /// <summary>
        /// Replays the statement/question presentation from the Gateway before entry is requested.
        /// The PageFSM, context, Hub, and active execution runtime retain their identities.
        /// </summary>
        public bool ReplayFirstContact()
        {
            lock (_lifecycleGate)
            {
                if (_disposed || !CanReplayFirstContact)
                    return false;

                _handle.TransitionTo(FirstContactFirstLabel);
                Update();
                return CurrentState == FirstContactFirstLabel;
            }
        }

        public void RequestEnter()
        {
            lock (_lifecycleGate)
            {
                // Preserve early intent while the first-contact sequence is still
                // running. The Gateway transition remains the only place where
                // entry can begin; this merely latches the visitor's request.
                var canRequestEntry = CurrentState is
                    FirstContactFirstLabel or
                    FirstContactTransition or
                    FirstContactSecondLabel or
                    Gateway;

                if (_disposed || !canRequestEntry || Context.EnterRequested)
                    return;

                Context.EnterRequested = true;
                Update();
            }
        }

        public void SignalLivingGuiPopulated() => Context.LivingGuiPopulated = true;
        public void SignalMonikerReady() => Context.MonikerReady = true;
        public void SignalGravityReleased() => Context.GravityReleased = true;
        public void SignalLivingGuiFallen() => Context.LivingGuiFallen = true;

        private void HandleLivingGuiChanged() => LivingGuiChanged?.Invoke();
        public void SignalNavigationReady() => Context.NavigationReady = true;

        public void Shutdown()
        {
            if (!_disposed) _handle.TransitionTo(ShutdownState);
        }

        public void Update()
        {
            lock (_lifecycleGate)
            {
                if (_disposed)
                    return;

                _hub.Update();
                StateChanged?.Invoke(CurrentState);
            }
        }

        public void Dispose()
        {
            lock (_lifecycleGate)
            {
                if (_disposed) return;

                _livingGuiRuntime.PopulationChanged -= HandleLivingGuiChanged;
                _livingGuiRuntime.Dispose();
                FsmApiCompat.Interaction.DestroyFiniteStateMachine("PageFSM", _processingGroup);
                FsmApiCompat.Interaction.DestroyFiniteStateMachine("GravityFSM", _gravityProcessingGroup);
                _disposed = true;
            }
        }
    }
}
