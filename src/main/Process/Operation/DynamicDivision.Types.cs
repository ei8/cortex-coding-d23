using System.Collections.Generic;
using System.Linq;

namespace ei8.Cortex.Coding.d23.Process.Operation
{
    public partial class DynamicDivision
    {
        public class WorkingMemoryInfo
        (
            IOperandChunk dividend,
            IOperandChunk divisor,
            IListChunk<INeuronChunk>? currentDividend,
            IListChunk<INeuronChunk>? currentSubtrahend,
            IResultChunk quotient
        ) :
            WorkingMemoryBase
            <
                IOperandChunk,
                IOperandChunk,
                IListChunk<INeuronChunk>?,
                IListChunk<INeuronChunk>?,
                IResultChunk
            >
            (
                dividend,
                divisor,
                currentDividend,
                currentSubtrahend,
                quotient
            ),
            IAsyncOperationWorkingMemory
        {
            public IEnumerable<INeuronChunk> GetCurrent()
            {
                var result = new List<INeuronChunk>();
                if
                (
                    this.Dividend.CurrentDigit != null
                )
                    result.AddRange
                    (
                        [
                            this.Dividend.DigitValues.Items.Single
                            (
                                mv => mv.Neuron.Tag.EndsWith
                                (
                                    this.Dividend.CurrentDigit.Neuron.Tag.Last()
                                )
                            ),
                        ]
                    );

                return result;
            }

            public IOperandChunk Dividend => this.Content1;

            public IOperandChunk Divisor => this.Content2;

            public IListChunk<INeuronChunk>? CurrentDividend { get => this.Content3; set => this.Content3 = value; }

            public IListChunk<INeuronChunk>? CurrentSubtrahend { get => this.Content4; set => this.Content4 = value; }

            public IResultChunk Quotient => this.Content5;
        }
    }
}
