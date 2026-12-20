using NLog;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ei8.Cortex.Coding.d23.Process.Operation
{
     public partial class DynamicDivision :
        FiniteCompositeProcessBase
        <
            DynamicDivision.WorkingMemoryInfo,
            DynamicComparison,
            DynamicMultiplication,
            DynamicSubtraction,
            Action<DynamicDivision>
        >
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        private readonly Comparison.WorkingMemoryInfo comparatorWorkingMemory;
        private readonly DynamicMultiplication.WorkingMemoryInfo multiplicationWorkingMemory;
        private readonly Subtraction.WorkingMemoryInfo subtractionWorkingMemory;

        public DynamicDivision
        (
            DynamicDivision.WorkingMemoryInfo workingMemory,
            Comparison.WorkingMemoryInfo comparatorWorkingMemory,
            DynamicMultiplication.WorkingMemoryInfo multiplicationWorkingMemory,
            Subtraction.WorkingMemoryInfo subtractionWorkingMemory,
            Action<DynamicDivision> completionCallback
        ) :
            base
            (
                workingMemory,
                completionCallback
            )
        {
            this.comparatorWorkingMemory = comparatorWorkingMemory;
            this.multiplicationWorkingMemory = multiplicationWorkingMemory;
            this.subtractionWorkingMemory = subtractionWorkingMemory;
        }

        public override IEnumerable<Neuron> GetCurrent()
        {
            List<Neuron> result = [];

            // TODO: Use Next to determine current operation
            if (this.DynamicComparator != null)
                result.AddRange(this.DynamicComparator.GetCurrent());
            else if (this.DynamicMultiplication != null)
                result.AddRange(this.DynamicMultiplication.GetCurrent());
            else if (this.DynamicSubtraction != null)
                result.AddRange(this.DynamicSubtraction.GetCurrent());
            else
            {
                // if currentDividend has not been set (initializing)
                this.WorkingMemory.CurrentDividend ??= new ListChunk<INeuronChunk>();

                // if dividend currentDigit exists
                if (this.WorkingMemory.Dividend.Cursor != null)
                {
                    this.WorkingMemory.CurrentDividend.Items.Insert(0, this.WorkingMemory.Dividend.Cursor);

                    DynamicDivision.logger.Info
                    (
                        new LogMessageGenerator
                        (
                            () =>
                                $"Updated current Dividend: {string.Join
                                    (
                                        string.Empty,
                                        this.WorkingMemory.CurrentDividend.Items.Reverse().Select(s => s.Neuron.Tag[^1].ToString())
                                    )}"
                        )
                    );

                    this.DynamicComparator = DynamicDivision.CreateDynamicComparator
                    (
                        this.WorkingMemory,
                        this.comparatorWorkingMemory,
                        () =>
                        {
                            this.DynamicComparator = null;

                            this.DynamicMultiplication = DynamicDivision.CreateDynamicMultiplication
                            (
                                this.WorkingMemory,
                                this.multiplicationWorkingMemory,
                                () =>
                                {
                                    this.DynamicMultiplication = null;
                                    
                                    this.DynamicSubtraction = DynamicDivision.CreateDynamicSubtraction
                                    (
                                        this.WorkingMemory,
                                        this.subtractionWorkingMemory,
                                        () =>
                                        {
                                            this.DynamicSubtraction = null;

                                            this.WorkingMemory.Dividend.UpdateCursor(false);
                                        }
                                    );
                                }
                            );
                        }
                    );
                    // otherwise, complete operation
                }
                else
                    this.Complete();
            }

            return result;
        }

        private static DynamicComparison? CreateDynamicComparator
        (
            WorkingMemoryInfo workingMemory,
            Comparison.WorkingMemoryInfo comparatorWorkingMemoryInfo,
            Action complete
        )
        {
            ArgumentNullException.ThrowIfNull(workingMemory.CurrentDividend);
            ArgumentNullException.ThrowIfNull(workingMemory.Dividend.Cursor);
            ArgumentNullException.ThrowIfNull(workingMemory.Divisor.Value);

            IEnumerable<INeuronChunk> comparand1Value =
                [
                    .. workingMemory.Divisor.Value.Items.Select(c => new NeuronChunk(c.Neuron))                    
                ];
            IEnumerable<INeuronChunk> comparand2Value = 
                [
                    .. workingMemory.CurrentDividend.Items.Select(ad => new NeuronChunk(ad.Neuron))
                ];

            DynamicDivision.logger.Info
                    (
                        new LogMessageGenerator
                        (
                            () =>
                                $"Creating Dynamic Comparator with Comparands: {
                                    string.Join
                                    (
                                        string.Empty,
                                        comparand1Value.Reverse().Select(s => s.Neuron.Tag[^1].ToString())
                                    )},{
                                    string.Join
                                    (
                                        string.Empty,
                                        comparand2Value.Reverse().Select(s => s.Neuron.Tag[^1].ToString())
                                    )}"
                        )
                    );

            return new
            (
                new
                (
                    new OperandChunk
                    (
                        comparatorWorkingMemoryInfo.Comparand1.DigitValues,
                        new EnumerableChunk<INeuronChunk>(comparand1Value),
                        false
                    ),
                    new OperandChunk
                    (
                        comparatorWorkingMemoryInfo.Comparand2.DigitValues,
                        new EnumerableChunk<INeuronChunk>(comparand2Value),
                        false
                    ),
                    ResultChunk.CloneWithoutValue((ResultChunk)comparatorWorkingMemoryInfo.AreEqual),
                    ResultChunk.CloneWithoutValue((ResultChunk)comparatorWorkingMemoryInfo.IsLessThan),
                    ResultChunk.CloneWithoutValue((ResultChunk)comparatorWorkingMemoryInfo.IsGreaterThan)
                ),
                (a) =>
                {
                    // get quotient digit based on last isLessThan or areEqual result
                    if
                    (
                        workingMemory.Quotient.DigitValuesArray.TryGetValueByComparer
                        (
                            n =>
                                a.WorkingMemory.AreEqual.ValueArray[^1].Neuron.Tag.EndsWith('1') ||
                                a.WorkingMemory.IsLessThan.ValueArray[^1].Neuron.Tag.EndsWith('1') ?
                                    n.Tag.EndsWith('1') : 
                                    n.Tag.EndsWith('0'),
                            out var quotientDigit
                        )
                    )
                    {
                        // add digit to quotient
                        workingMemory.Quotient.Value.Add(quotientDigit);
                        DynamicDivision.logger.Info
                        (
                            new LogMessageGenerator(() => $"Added to Quotient: {quotientDigit.Neuron.ToReadableString()}")
                        );
                    }

                    complete();
                }
            );
        }

        private static DynamicMultiplication? CreateDynamicMultiplication
        (
            WorkingMemoryInfo workingMemory,
            DynamicMultiplication.WorkingMemoryInfo multiplicationWorkingMemoryInfo,
            Action complete
        )
        {
            return new
            (
                new
                (
                    new OperandChunk
                    (
                        multiplicationWorkingMemoryInfo.Multiplicand.DigitValues,
                        new EnumerableChunk<INeuronChunk>
                        (
                            workingMemory.Divisor.ValueArray.Select(ad => new NeuronChunk(ad.Neuron))
                        )
                    ),
                    new OperandChunk
                    (
                        multiplicationWorkingMemoryInfo.Multiplier.DigitValues,
                        new EnumerableChunk<INeuronChunk>
                        (
                            [
                                new NeuronChunk(workingMemory.Quotient.ValueArray[^1].Neuron)
                            ]
                        )
                    ),
                    ResultChunk.CloneWithoutValue((ResultChunk)multiplicationWorkingMemoryInfo.Product)
                ),
                (a) =>
                {
                    workingMemory.CurrentSubtrahend = new ListChunk<INeuronChunk>(a.WorkingMemory.Product.ValueArray);
                    DynamicDivision.logger.Info
                    (
                        new LogMessageGenerator
                        (
                            () => 
                                $"Set as current Subtrahend: {
                                    string.Join
                                    (
                                        string.Empty,
                                        workingMemory.CurrentSubtrahend.Items.Reverse().Select(s => s.Neuron.Tag[^1].ToString())
                                    )
                                }"
                        )
                    );

                    complete();
                }
            );
        }

        private static DynamicSubtraction? CreateDynamicSubtraction
        (
            WorkingMemoryInfo workingMemory,
            Subtraction.WorkingMemoryInfo subtractionWorkingMemoryInfo,
            Action complete
        )
        {
            ArgumentNullException.ThrowIfNull(workingMemory.CurrentDividend);
            ArgumentNullException.ThrowIfNull(workingMemory.CurrentSubtrahend);

            IEnumerable<INeuronChunk> minuendValue =
                [
                    .. workingMemory.CurrentDividend.Items.Select(ad => new NeuronChunk(ad.Neuron))
                ];
            IEnumerable<INeuronChunk> subtrahendValue =
                [
                    .. workingMemory.CurrentSubtrahend.Items.Select(ad => new NeuronChunk(ad.Neuron))
                ];

            DynamicDivision.logger.Info
            (
                new LogMessageGenerator
                (
                    () =>
                        $"Creating Dynamic Subtraction with operands: {string.Join
                            (
                                string.Empty,
                                minuendValue.Reverse().Select(s => s.Neuron.Tag[^1].ToString())
                            )},{string.Join
                            (
                                string.Empty,
                                subtrahendValue.Reverse().Select(s => s.Neuron.Tag[^1].ToString())
                            )}"
                )
            );

            return new
            (
                new
                (
                    subtractionWorkingMemoryInfo.PrecedingBorrowValues,
                    new OperandChunk
                    (
                        subtractionWorkingMemoryInfo.Minuend.DigitValues,
                        new EnumerableChunk<INeuronChunk>(minuendValue)
                    ),
                    new OperandChunk
                    (
                        subtractionWorkingMemoryInfo.Subtrahend.DigitValues,
                        new EnumerableChunk<INeuronChunk>(subtrahendValue)
                    ),
                    ResultChunk.CloneWithoutValue((ResultChunk)subtractionWorkingMemoryInfo.Difference),
                    ResultChunk.CloneWithoutValue((ResultChunk)subtractionWorkingMemoryInfo.Borrow)
                ),
                (a) =>
                {
                    workingMemory.CurrentDividend = new ListChunk<INeuronChunk>([.. a.WorkingMemory.Difference.ValueArray]);
                    DynamicDivision.logger.Info
                    (
                        new LogMessageGenerator
                        (
                            () =>
                                $"Set as current Dividend: {string.Join
                                    (
                                        string.Empty,
                                        workingMemory.CurrentDividend.Items.Reverse().Select(s => s.Neuron.Tag[^1].ToString())
                                    )}"
                        )
                    );

                    complete();
                }
            );
        }

        public override bool HandleFire(Neuron targetNeuron)
        {
            ArgumentNullException.ThrowIfNull(this.WorkingMemory.Divisor.Value);

            var result = false;

            if (this.DynamicComparator != null)
                result = this.DynamicComparator.HandleFire(targetNeuron);
            else if (this.DynamicMultiplication != null)
                result = this.DynamicMultiplication.HandleFire(targetNeuron);
            else if (this.DynamicSubtraction != null)
                result = this.DynamicSubtraction.HandleFire(targetNeuron);
            
            return result;
        }

        private void Complete()
        {
            this.completionCallback(this);
            this.WorkingMemory.Quotient.Value.Clear();
        }

        public DynamicComparison? DynamicComparator
        {
            get => this.Process1;
            private set => this.Process1 = value;
        }

        public DynamicMultiplication? DynamicMultiplication
        {
            get => this.Process2;
            private set => this.Process2 = value;
        }

        public DynamicSubtraction? DynamicSubtraction
        {
            get => this.Process3;
            private set => this.Process3 = value;
        }
    }
}
