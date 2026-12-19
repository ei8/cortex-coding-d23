namespace ei8.Cortex.Coding.d23.Process
{
    public interface IOperandChunk :
        IAggregateChunk
        <
            IEnumerableChunk<INeuronChunk>,
            IEnumerableChunk<INeuronChunk>?,
            INeuronChunk?
        >,
        IDigitValueArray
    {
        public IEnumerableChunk<INeuronChunk> DigitValues { get; }
        public IEnumerableChunk<INeuronChunk>? Value { get; }
        public INeuronChunk? Cursor { get; }
    }

    internal interface IWriteOperandChunk
    {
        void SetCursor(INeuronChunk? value);
    }

    internal interface IWritableOperandChunk :
        IOperandChunk,
        IWriteOperandChunk
    {
    }
}
