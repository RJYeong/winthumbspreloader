using System;

namespace WinThumbsPreloader
{
    //Chooses the number of workers from measured throughput (hill climbing).
    //A change of worker count is kept only when throughput rises by more than 5 percent; otherwise it is undone.
    //When neither more nor fewer workers help, the count is held, then tested again later because file sizes vary.
    //This class has no dependency on Windows or on threads.
    class AdaptiveWorkerController
    {
        public const int MinimumWorkerCount = 1;
        public const int MaximumWorkerCount = 64;
        public const int InitialWorkerCount = 8;

        private const double RequiredImprovementRatio = 1.05;
        private const double WorkerCountStepRatio = 1.5;
        private const int MeasurementsToHold = 5;

        private enum ControllerPhase
        {
            MeasuringBaseline,
            TestingNewWorkerCount,
            Holding
        }

        private ControllerPhase phase = ControllerPhase.MeasuringBaseline;
        private bool isAddingWorkers = true;
        private bool oppositeDirectionAlreadyFailed = false;
        private int baselineWorkerCount;
        private double baselineImagesPerSecond;
        private int remainingHoldMeasurements;

        public int WorkerCount { get; private set; }

        public AdaptiveWorkerController()
        {
            WorkerCount = InitialWorkerCount;
        }

        //Takes the throughput measured at the current worker count, and returns the worker count to use next
        public int RecordThroughput(double imagesPerSecond)
        {
            switch (phase)
            {
                case ControllerPhase.MeasuringBaseline:
                    SetBaseline(imagesPerSecond);
                    TestNextWorkerCount();
                    break;

                case ControllerPhase.TestingNewWorkerCount:
                    if (imagesPerSecond > baselineImagesPerSecond * RequiredImprovementRatio)
                    {
                        //Going back would return to the slower count, so only the current direction is still open
                        SetBaseline(imagesPerSecond);
                        oppositeDirectionAlreadyFailed = true;
                        TestNextWorkerCount();
                    }
                    else
                    {
                        WorkerCount = baselineWorkerCount;
                        if (oppositeDirectionAlreadyFailed)
                        {
                            StartHolding();
                        }
                        else
                        {
                            isAddingWorkers = !isAddingWorkers;
                            oppositeDirectionAlreadyFailed = true;
                            phase = ControllerPhase.MeasuringBaseline;
                        }
                    }
                    break;

                case ControllerPhase.Holding:
                    remainingHoldMeasurements--;
                    if (remainingHoldMeasurements <= 0)
                    {
                        isAddingWorkers = true;
                        oppositeDirectionAlreadyFailed = false;
                        SetBaseline(imagesPerSecond);
                        TestNextWorkerCount();
                    }
                    break;
            }
            return WorkerCount;
        }

        private void SetBaseline(double imagesPerSecond)
        {
            baselineWorkerCount = WorkerCount;
            baselineImagesPerSecond = imagesPerSecond;
        }

        private void TestNextWorkerCount()
        {
            int nextWorkerCount = CalculateNextWorkerCount();
            if (nextWorkerCount == WorkerCount && !oppositeDirectionAlreadyFailed)
            {
                //Already at the limit in this direction, so test the other one
                isAddingWorkers = !isAddingWorkers;
                oppositeDirectionAlreadyFailed = true;
                nextWorkerCount = CalculateNextWorkerCount();
            }
            if (nextWorkerCount == WorkerCount)
            {
                StartHolding();
                return;
            }
            WorkerCount = nextWorkerCount;
            phase = ControllerPhase.TestingNewWorkerCount;
        }

        private int CalculateNextWorkerCount()
        {
            int nextWorkerCount = isAddingWorkers
                ? Math.Max(WorkerCount + 1, (int)(WorkerCount * WorkerCountStepRatio))
                : Math.Min(WorkerCount - 1, (int)(WorkerCount / WorkerCountStepRatio));
            return Math.Max(MinimumWorkerCount, Math.Min(MaximumWorkerCount, nextWorkerCount));
        }

        private void StartHolding()
        {
            remainingHoldMeasurements = MeasurementsToHold;
            phase = ControllerPhase.Holding;
        }
    }
}
