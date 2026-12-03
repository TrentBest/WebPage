using System;
using System.Collections.Generic;
using System.Linq;
using TheSingularityWorkshop.FSM_API;

namespace TheSingularityWorkshop.SingularityHub;

/// <summary>Runtime Hub coordinating MicroBundle arbitration, process groups, warehouse identities, and routing.</summary>
public sealed class SingularityHub : ISingularityHub
{
    /// <summary>Maximum number of arbitration rounds permitted for one pipeline execution.</summary>
    public const int MaximumArbitrationRounds = 10;
    private readonly List<ProcessGroupRegistration> _registrations = new();
    private readonly Dictionary<ulong, ProcessGroupState> _processGroups = new();
    private readonly Dictionary<ulong, WarehouseAddress> _warehouseIdentities = new();
    private readonly Dictionary<ulong, IMicroBundle> _availableBundles = new();
    private readonly List<IMicroBundle> _loadedBundles = new();
    private readonly HashSet<ulong> _loadingBundles = new();
    private readonly HashSet<ulong> _loadAttempts = new();
    private readonly Action<string> _update;

    /// <summary>Creates a Hub using the FSM API update sink.</summary>
    public SingularityHub() : this(FsmApiCompat.Interaction.Update) { }
    /// <summary>Creates a Hub using the supplied process-group update sink.</summary>
    public SingularityHub(Action<string> update)
    {
        _update=update??throw new ArgumentNullException(nameof(update));
        Audit=new ArbitrationAudit();
        Routing=new SingularityRouting();
        Configuration=new SingularityHubConfiguration();
    }
    /// <summary>Gets bundles that completed installation.</summary>
    public IReadOnlyCollection<IMicroBundle> LoadedBundles=>_loadedBundles;
    /// <summary>Gets bundles registered as available for installation.</summary>
    public IReadOnlyCollection<IMicroBundle> AvailableBundles=>_availableBundles.Values;
    /// <summary>Gets the arbitration audit sink.</summary>
    public IArbitrationAudit Audit{get;}
    /// <summary>Gets the Hub routing table.</summary>
    public ISingularityRouting Routing{get;}
    /// <summary>Gets the configuration describing what the current Hub level renders.</summary>
    public ISingularityHubConfiguration Configuration{get;}
    /// <summary>Gets the registered process-group declarations.</summary>
    public IReadOnlyList<ProcessGroupRegistration> ProcessGroups=>_registrations;
    /// <summary>Gets process groups currently in the active lifecycle state.</summary>
    public IReadOnlyCollection<ProcessGroupSnapshot> ActiveGroups=>
        _processGroups.Where(pair=>pair.Value==ProcessGroupState.Active)
            .Select(pair=>new ProcessGroupSnapshot(pair.Key,pair.Value)).ToArray();

    /// <summary>
    /// Clears manifest-owned bundle/runtime registrations while preserving the Hub scheduler
    /// process groups registered by the active PageFSM.
    /// </summary>
    public void ResetManifestRuntime()
    {
        _warehouseIdentities.Clear();
        _availableBundles.Clear();
        _loadedBundles.Clear();
        _loadingBundles.Clear();
        _loadAttempts.Clear();

        if (Routing is SingularityRouting routing)
            routing.Clear();
        if (Configuration is SingularityHubConfiguration configuration)
            configuration.Clear();
        if (Audit is ArbitrationAudit audit)
            audit.Clear();
    }

    /// <summary>Captures every manifest-owned registry without replacing Hub or scheduler identity.</summary>
    public ManifestRuntimeSnapshot CaptureManifestRuntime() => new(
        this,
        new Dictionary<ulong, WarehouseAddress>(_warehouseIdentities),
        new Dictionary<ulong, IMicroBundle>(_availableBundles),
        _loadedBundles.ToArray(),
        _loadingBundles.ToArray(),
        _loadAttempts.ToArray(),
        Routing.Routes.ToArray(),
        Configuration.Hubs.ToArray(),
        Audit.Events.ToArray());

    /// <summary>
    /// Restores a snapshot captured by this Hub. Process-group registrations and lifecycle
    /// state are deliberately excluded because they belong to the PageFSM/session lifetime.
    /// </summary>
    public void RestoreManifestRuntime(ManifestRuntimeSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (!ReferenceEquals(snapshot.Owner, this))
            throw new ArgumentException("A manifest snapshot can only be restored to the Hub that captured it.", nameof(snapshot));

        _warehouseIdentities.Clear();
        foreach (var pair in snapshot.WarehouseIdentities)
            _warehouseIdentities.Add(pair.Key, pair.Value);

        _availableBundles.Clear();
        foreach (var pair in snapshot.AvailableBundles)
            _availableBundles.Add(pair.Key, pair.Value);

        _loadedBundles.Clear();
        _loadedBundles.AddRange(snapshot.LoadedBundles);

        _loadingBundles.Clear();
        foreach (var id in snapshot.LoadingBundles)
            _loadingBundles.Add(id);

        _loadAttempts.Clear();
        foreach (var id in snapshot.LoadAttempts)
            _loadAttempts.Add(id);

        if (Routing is SingularityRouting routing)
        {
            routing.Clear();
            foreach (var route in snapshot.Routes)
                routing.Register(route);
        }
        else
        {
            throw new InvalidOperationException("The Hub routing implementation does not support exact manifest restoration.");
        }

        if (Configuration is SingularityHubConfiguration configuration)
        {
            configuration.Clear();
            foreach (var definition in snapshot.HubDefinitions)
                configuration.Register(definition);
        }
        else
        {
            throw new InvalidOperationException("The Hub configuration implementation does not support exact manifest restoration.");
        }

        if (Audit is ArbitrationAudit audit)
        {
            audit.Clear();
            foreach (var entry in snapshot.AuditEvents)
                audit.Record(entry);
        }
        else
        {
            throw new InvalidOperationException("The Hub audit implementation does not support exact manifest restoration.");
        }
    }

    /// <summary>Immutable copy of manifest-owned Hub state; process-group state is intentionally absent.</summary>
    public sealed class ManifestRuntimeSnapshot
    {
        internal ManifestRuntimeSnapshot(
            SingularityHub owner,
            Dictionary<ulong, WarehouseAddress> warehouseIdentities,
            Dictionary<ulong, IMicroBundle> availableBundles,
            IMicroBundle[] loadedBundles,
            ulong[] loadingBundles,
            ulong[] loadAttempts,
            SingularityRoute[] routes,
            SingularityHubDefinition[] hubDefinitions,
            ArbitrationEvent[] auditEvents)
        {
            Owner = owner;
            WarehouseIdentities = warehouseIdentities;
            AvailableBundles = availableBundles;
            LoadedBundles = loadedBundles;
            LoadingBundles = loadingBundles;
            LoadAttempts = loadAttempts;
            Routes = routes;
            HubDefinitions = hubDefinitions;
            AuditEvents = auditEvents;
        }

        internal SingularityHub Owner { get; }
        internal Dictionary<ulong, WarehouseAddress> WarehouseIdentities { get; }
        internal Dictionary<ulong, IMicroBundle> AvailableBundles { get; }
        internal IMicroBundle[] LoadedBundles { get; }
        internal ulong[] LoadingBundles { get; }
        internal ulong[] LoadAttempts { get; }
        internal SingularityRoute[] Routes { get; }
        internal SingularityHubDefinition[] HubDefinitions { get; }
        internal ArbitrationEvent[] AuditEvents { get; }
    }

    /// <summary>Registers one process group, optionally under an existing parent.</summary>
    public SingularityHub RegisterProcessGroup(string processGroup,string? parentProcessGroup=null)
    {
        if(string.IsNullOrWhiteSpace(processGroup))throw new ArgumentException("A process group name is required.",nameof(processGroup));
        if(_registrations.Exists(x=>x.Name==processGroup))throw new InvalidOperationException($"Process group '{processGroup}' is already registered.");
        if(parentProcessGroup is not null&&!_registrations.Exists(x=>x.Name==parentProcessGroup))throw new InvalidOperationException($"Parent process group '{parentProcessGroup}' must be registered first.");
        _registrations.Add(new ProcessGroupRegistration(processGroup,parentProcessGroup)); return this;
    }
    /// <summary>Registers several root process groups.</summary>
    public SingularityHub RegisterProcessGroups(params string[] processGroups)
    {
        if(processGroups is null)throw new ArgumentNullException(nameof(processGroups));
        foreach(var processGroup in processGroups)RegisterProcessGroup(processGroup); return this;
    }
    /// <summary>Updates all root process groups.</summary>
    public void Update(){foreach(var registration in _registrations.Where(x=>x.ParentName is null).ToArray())_update(registration.Name);}
    /// <summary>Updates direct child process groups under a parent.</summary>
    public void UpdateNestedProcessGroups(string parentProcessGroup)
    {
        if(string.IsNullOrWhiteSpace(parentProcessGroup))throw new ArgumentException("A parent process group name is required.",nameof(parentProcessGroup));
        foreach(var registration in _registrations.Where(x=>x.ParentName==parentProcessGroup).ToArray())_update(registration.Name);
    }
    /// <summary>Updates one registered process group.</summary>
    public void UpdateProcessGroup(string processGroup)
    {
        if(string.IsNullOrWhiteSpace(processGroup))throw new ArgumentException("A process group name is required.",nameof(processGroup));
        if(!_registrations.Exists(x=>x.Name==processGroup))throw new InvalidOperationException($"Process group '{processGroup}' is not registered.");
        _update(processGroup);
    }
    /// <summary>Registers a MicroBundle as available without loading it.</summary>
    public bool RegisterBundle(IMicroBundle bundle)
    {
        if(bundle is null)throw new ArgumentNullException(nameof(bundle));
        return _availableBundles.TryAdd(bundle.Id,bundle);
    }
    /// <summary>Loads a registered MicroBundle once and invokes its load hook.</summary>
    public bool LoadBundle(IMicroBundle bundle)
    {
        if(bundle is null)throw new ArgumentNullException(nameof(bundle));
        if(_loadedBundles.Any(existing=>existing.Id==bundle.Id)||_loadAttempts.Contains(bundle.Id))return false;
        if(_availableBundles.TryGetValue(bundle.Id,out var registered)&&!ReferenceEquals(registered,bundle))return false;
        _availableBundles.TryAdd(bundle.Id,bundle);
        if(!_loadingBundles.Add(bundle.Id))return false;
        _loadAttempts.Add(bundle.Id);
        try{bundle.LoadBundle(this);_loadedBundles.Add(bundle);return true;}
        finally{_loadingBundles.Remove(bundle.Id);}
    }
    /// <summary>Attempts to load an available bundle by stable identity.</summary>
    public bool TryLoadBundle(ulong bundleId)=>_availableBundles.TryGetValue(bundleId,out var bundle)&&LoadBundle(bundle);
    /// <summary>Attempts to retrieve an installed bundle by stable identity.</summary>
    public bool TryGetLoadedBundle(ulong bundleId,out IMicroBundle? bundle){bundle=_loadedBundles.FirstOrDefault(existing=>existing.Id==bundleId);return bundle is not null;}
    /// <summary>Executes bounded arbitration across all loaded bundles.</summary>
    public int ExecuteArbitrationPipeline()
    {
        var mutations=0;
        for(var round=0;round<MaximumArbitrationRounds;round++)
        {
            var changed=false;
            foreach(var bundle in _loadedBundles.ToArray())
            {
                if(!bundle.Arbitrate(this,round))continue;
                changed=true;mutations++;
                Audit.Record(new ArbitrationEvent(round,bundle.Id,bundle.Ontology.StructuralId,MutationType.StructuralMutation,0));
            }
            if(!changed)break;
        }
        return mutations;
    }
    /// <summary>Attempts to resolve a warehouse identity.</summary>
    public bool TryResolve(ulong identity,out WarehouseAddress address)=>_warehouseIdentities.TryGetValue(identity,out address);
    /// <summary>Maps a compact identity to a warehouse address.</summary>
    public void MapWarehouseIdentity(ulong identity,WarehouseAddress address)=>_warehouseIdentities[identity]=address;
    /// <summary>Registers a process-group identity.</summary>
    public bool Register(ulong id){if(_processGroups.ContainsKey(id))return false;_processGroups[id]=ProcessGroupState.Registered;return true;}
    /// <summary>Activates a registered process-group identity.</summary>
    public bool Activate(ulong id){if(!_processGroups.TryGetValue(id,out var state)||state!=ProcessGroupState.Registered)return false;_processGroups[id]=ProcessGroupState.Active;return true;}
    /// <summary>Completes an active process-group identity.</summary>
    public bool Complete(ulong id){if(!_processGroups.TryGetValue(id,out var state)||state!=ProcessGroupState.Active)return false;_processGroups[id]=ProcessGroupState.Completed;return true;}
    /// <summary>Immutable registration describing a process group and optional parent.</summary>
    public sealed record ProcessGroupRegistration
    {
        /// <summary>Creates a process-group registration.</summary>
        /// <param name="name">The process-group name.</param>
        /// <param name="parentName">The optional parent process-group name.</param>
        public ProcessGroupRegistration(string name, string? parentName)
        {
            Name = name;
            ParentName = parentName;
        }

        /// <summary>Gets the process-group name.</summary>
        public string Name { get; }

        /// <summary>Gets the optional parent process-group name.</summary>
        public string? ParentName { get; }
    }
}
/// <summary>In-memory arbitration audit implementation.</summary>
public sealed class ArbitrationAudit:IArbitrationAudit
{
    private readonly List<ArbitrationEvent> _events=new();
    /// <summary>Gets all recorded arbitration events in insertion order.</summary>
    public IReadOnlyList<ArbitrationEvent> Events=>_events;
    /// <summary>Records one arbitration event.</summary>
    public void Record(ArbitrationEvent arbitrationEvent)=>_events.Add(arbitrationEvent);
    /// <summary>Clears audit events when the active manifest runtime is reset.</summary>
    public void Clear() => _events.Clear();
}
