using System;

namespace ei8.Cortex.Coding.d23.Process.Operation
{
    public class DynamicSubtraction
    (
        Subtraction.WorkingMemoryInfo workingMemory,
        Action<DynamicSubtraction> completionCallback
    ) :
        SyncOperationFiniteProcessBase
        <
            DynamicSubtraction,
            Subtraction.WorkingMemoryInfo
        >
        (
            workingMemory,
            completionCallback
        )
    {
        protected override bool IsTrackingDirectionNext => true;

        protected override bool IsDigitProgressionAscending => true;
    }
}
