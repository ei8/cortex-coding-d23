using ei8.Cortex.Coding.Mirrors;
using ei8.Cortex.Coding.Spiker;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace ei8.Cortex.Coding.d23
{
    public interface ISpikable : IneurUL, INotifyPropertyChanged
    {
        event EventHandler<FiredEventArgs>? Fired;
        event EventHandler<TriggeredEventArgs>? Triggered;
        void Initialize(IEnumerable<MirrorConfig>? mirrorConfigs);
        void Spike(params Neuron[] neurons);
        TimeSpan RefractoryPeriod { get; set; }
        TimeSpan RelatedSpikesPeriod { get; set; }
    }
}
