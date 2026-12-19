using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace ei8.Cortex.Coding.d23.Process
{
    public class OperandChunk
    (
        IEnumerableChunk<INeuronChunk> digitValues,
        // TODO: should validate that each chunk in value exists in specified digitValues above
        IEnumerableChunk<INeuronChunk>? value,
        INeuronChunk? cursor
    ) :
        AggregateChunkBase
        <
            IEnumerableChunk<INeuronChunk>,
            IEnumerableChunk<INeuronChunk>?,
            INeuronChunk?
        >
        (
            digitValues,
            value,
            cursor
        ),
        IWritableOperandChunk
    {
        private INeuronChunk[]? digitValuesArray;

        private INeuronChunk[]? valueArray;

        public OperandChunk
        (
            IEnumerableChunk<INeuronChunk> digitValues
        ) :
            this
            (
                digitValues,
                null,
                null
            )
        {
        }

        public OperandChunk
        (
            IEnumerableChunk<INeuronChunk> digitValues,
            IEnumerableChunk<INeuronChunk> value
        ) :
            this
            (
                digitValues,
                value,
                true
            )
        { 
        }

        public OperandChunk
        (
            IEnumerableChunk<INeuronChunk> digitValues,
            IEnumerableChunk<INeuronChunk> value,
            bool ascending
        ) :
            this
            (
                digitValues,
                value,
                ascending ?
                    value.Items.First() :
                    value.Items.Last()
            )
        {
        }

        public IEnumerableChunk<INeuronChunk> DigitValues => this.Content1;

        public INeuronChunk[] DigitValuesArray
        {
            get
            {
                this.digitValuesArray ??= [.. this.DigitValues.Items];

                return this.digitValuesArray;
            }
        }

        public IEnumerableChunk<INeuronChunk>? Value => this.Content2;

        public INeuronChunk? Cursor => this.Content3;

        public INeuronChunk[] ValueArray
        {
            get
            {
                if (this.Value != null && this.valueArray == null)
                    this.valueArray = [.. this.Value.Items];

                return this.valueArray ?? [];
            }
        }

        void IWriteOperandChunk.SetCursor(INeuronChunk? value) =>
            this.Content3 = value;
    }
}
