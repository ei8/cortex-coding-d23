using ei8.Cortex.Coding.Mirrors;
using ei8.Cortex.Coding.Spiker;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace ei8.Cortex.Coding.d23
{
    public abstract class SpikableBase(ISpikeService spikeService) : neurULBase, ISpikable
    {
        public event EventHandler<TriggeredEventArgs>? Triggered;

        public event EventHandler<FiredEventArgs>? Fired;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected readonly Network network = new();
        protected readonly ISpikeService spikeService = spikeService;

        protected override IEnumerable<ReadOnlyNetwork> GetNetworks() => [this.network];

        public virtual void Initialize([NotNull] IEnumerable<MirrorConfig>? mirrorConfigs) =>
            ArgumentNullException.ThrowIfNull(mirrorConfigs);

        protected virtual void OnFired(FiredEventArgs e) =>
            this.Fired?.Invoke(this, e);

        protected void OnPropertyChanged
        (
            [CallerMemberName]
            string? propertyName = null
        ) =>
            this.PropertyChanged?.Invoke
            (
                this,
                new(propertyName)
            );

        protected virtual void OnTriggered(TriggeredEventArgs e) =>
            this.Triggered?.Invoke(this, e);

        public virtual void Spike(params Neuron[] neurons)
        {
            this.spikeService.Spike(
                neurons,
                this.Network,
                this.RefractoryPeriod
            );
        }

        public TimeSpan RefractoryPeriod { get; set; }
        public TimeSpan RelatedSpikesPeriod { get; set; }
    }
}
