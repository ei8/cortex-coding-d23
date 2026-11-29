using System;

namespace ei8.Cortex.Coding.d23.Process.Operation
{
    public class DynamicAddition
    (
        Addition.WorkingMemoryInfo workingMemory,
        Action<DynamicAddition> completionCallback
    ) :
        SyncOperationFiniteProcessBase
        <
            DynamicAddition,
            Addition.WorkingMemoryInfo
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
