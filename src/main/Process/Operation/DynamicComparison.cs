using System;
using System.Linq;

namespace ei8.Cortex.Coding.d23.Process.Operation
{
    public class DynamicComparison
    (
        Comparison.WorkingMemoryInfo workingMemory,
        Action<DynamicComparison> completionCallback
    ) :
        SyncOperationFiniteProcessBase
        <
            DynamicComparison,
            Comparison.WorkingMemoryInfo
        >
        (
            workingMemory,
            completionCallback
        )
    {
        protected override bool IsCursorAscending => false;

        protected override bool IsComplete() =>
            base.IsComplete() ||
            this.WorkingMemory.IsLessThan.Value.Items.Last().Neuron.Tag.EndsWith('1') ||
            this.WorkingMemory.IsGreaterThan.Value.Items.Last().Neuron.Tag.EndsWith('1');
    }
}
