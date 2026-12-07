using System;
using System.Threading;
using System.Threading.Tasks;
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.SingularityHub;
using HubKernel = TheSingularityWorkshop.SingularityHub.SingularityHub;

namespace TheSingularityWorkshop.Services
{
    /// <summary>
    /// Compatibility facade over the real page-level FSM.
    /// FSM_API owns progression; the application heartbeat advances the page FSM,
    /// while the session-scoped SingularityHub instance owns the process-group scheduler.
    /// </summary>
    public sealed class FSMManagerService : IDisposable
    {
        private const int HeartbeatMilliseconds = 33;

        private readonly CancellationTokenSource _shutdown = new();
        private readonly PeriodicTimer _heartbeat = new(TimeSpan.FromMilliseconds(HeartbeatMilliseconds));
        private readonly Task _heartbeatTask;
        private bool _disposed;
        private IExperienceExecutionRuntime _executionRuntime = default!;

        public PageFSM Page { get; }
        public IExperienceExecutionRuntime ExecutionRuntime => Volatile.Read(ref _executionRuntime);
        public PageStateContext Context => ExecutionRuntime.Context;
        public string CurrentState => ExecutionRuntime.CurrentState;
        public string LivingGuiState => ExecutionRuntime.LivingGuiState;
        public string LivingGuiActivePhase => ExecutionRuntime.LivingGuiActivePhase;
        public bool LivingGuiIsValid => ExecutionRuntime.LivingGuiIsValid;
        public TimeSpan MonikerPresentationDuration => ExecutionRuntime.MonikerPresentationDuration;
        /// <summary>Point-in-time observation of the canonical page/Living GUI runtime.</summary>
        public PageFSM.RuntimeObservation Observation => ExecutionRuntime.Observe();

        public event Action<string>? StateChanged
        {
            add => Page.StateChanged += value;
            remove => Page.StateChanged -= value;
        }

        public event Action? LivingGuiChanged
        {
            add => Page.LivingGuiChanged += value;
            remove => Page.LivingGuiChanged -= value;
        }

        /// <summary>
        /// Creates the page FSM against the application's registered Hub.
        /// This is the critical composition boundary: PageFSM and LivingGuiFsm must
        /// schedule through the same Hub instance that the host registered.
        /// </summary>
        public FSMManagerService(HubKernel hub)
        {
            Page = new PageFSM(hub);
            _executionRuntime = new PageFsmExecutionRuntime(Page);
            _heartbeatTask = RunHeartbeatAsync(_shutdown.Token);
        }

        /// <summary>Prepares a manifest-bound adapter without changing the active runtime.</summary>
        public IExperienceExecutionRuntime PrepareManifestExecution(IExperience experience, RuntimeAssembly assembly)
        {
            ArgumentNullException.ThrowIfNull(experience);
            ArgumentNullException.ThrowIfNull(assembly);
            return new PageFsmExecutionRuntime(Page, experience, assembly);
        }

        /// <summary>Routes future ticks and observations through a validated Experience adapter.</summary>
        public void ActivateExecutionRuntime(IExperienceExecutionRuntime runtime)
        {
            ArgumentNullException.ThrowIfNull(runtime);
            if (!ReferenceEquals(runtime.Page, Page))
                throw new InvalidOperationException("The execution adapter must preserve the active PageFSM instance.");
            if (!runtime.IsManifestBound)
                throw new InvalidOperationException("Only a validated manifest-bound Experience runtime can be activated.");

            Volatile.Write(ref _executionRuntime, runtime);
        }

        /// <summary>
        /// Restores a previously active adapter after a failed manifest transaction.
        /// This rollback-only seam permits the original unbound compatibility adapter,
        /// but still requires the exact PageFSM instance owned by this service.
        /// </summary>
        public void RestoreExecutionRuntime(IExperienceExecutionRuntime runtime)
        {
            ArgumentNullException.ThrowIfNull(runtime);
            if (!ReferenceEquals(runtime.Page, Page))
                throw new InvalidOperationException("A restored execution adapter must preserve the active PageFSM instance.");

            Volatile.Write(ref _executionRuntime, runtime);
        }

        public bool SkipFirstContact() => Page.SkipFirstContact();
        public bool ReplayFirstContact() => Page.ReplayFirstContact();

        public void RequestEnter() => ExecutionRuntime.RequestEnter();
        public void SignalLivingGuiPopulated() => ExecutionRuntime.SignalLivingGuiPopulated();
        public void SignalMonikerReady() => ExecutionRuntime.SignalMonikerReady();
        public void SignalGravityReleased() => ExecutionRuntime.SignalGravityReleased();
        public void SignalLivingGuiFallen() => ExecutionRuntime.SignalLivingGuiFallen();
        public void SignalNavigationReady() => ExecutionRuntime.SignalNavigationReady();
        public void Step() => ExecutionRuntime.Tick();
        public void Shutdown() => ExecutionRuntime.Shutdown();

        private async Task RunHeartbeatAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (await _heartbeat.WaitForNextTickAsync(cancellationToken))
                    ExecutionRuntime.Tick();
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // Normal service shutdown.
            }
        }

        public void Dispose()
        {
            if (_disposed) return;

            _disposed = true;
            _shutdown.Cancel();
            _heartbeat.Dispose();
            Page.Dispose();
            _shutdown.Dispose();
        }
    }
}
