using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.MVVM.Wizard
{
    public class StepManager<TExecutionController> where TExecutionController : IDeviceActivityPerformer
    {
        private LinkedListNode<WizardStep<TExecutionController>> _currentLinkedListStep;
        private bool _reconfiguringRoute;
        private LinkedList<WizardStep<TExecutionController>> _linkedSteps;

        public List<WizardStep<TExecutionController>> Steps { get; private set; }

        public void ProvideSteps(List<WizardStep<TExecutionController>> steps)
        {
            Steps = steps;
            _linkedSteps = new LinkedList<WizardStep<TExecutionController>>(Steps);
            CurrentLinkedListStep = _linkedSteps.First;
        }

        public LinkedListNode<WizardStep<TExecutionController>> CurrentLinkedListStep
        {
            get { return _currentLinkedListStep; }
            set
            {
                _currentLinkedListStep = value;
                if ((_linkedSteps.First == _currentLinkedListStep) && !_reconfiguringRoute)
                    ResetRoute();
            }
        }

        public LinkedListNode<WizardStep<TExecutionController>> FirstStep
        {
            get { return _linkedSteps != null ? _linkedSteps.First : null; }
        }

        public void ReworkListBasedOn(ViewTypesHolder vth)
        {
            if (vth == null)
                return;

            _reconfiguringRoute = true;
            try
            {
                RebuildLinkedList(vth);
                ResetListRelevancy();
            }
            finally
            {
                _reconfiguringRoute = false;
            }
        }

        private void ResetRoute()
        {
            var allStepsViewTypes = _linkedSteps.ToList().ConvertAll(x => x.ViewType);
            ReworkListBasedOn(new ViewTypesHolder() { IncludeViewTypes = allStepsViewTypes });
        }

        private void ResetListRelevancy()
        {
            Steps.ForEach(x => x.Relevant = false);
            var linkedStep = _linkedSteps.First;
            while (linkedStep != null)
            {
                linkedStep.Value.Relevant = true;
                linkedStep = linkedStep.Next;
            }
        }

        private void RebuildLinkedList(ViewTypesHolder vth)
        {
            var currentStep = CurrentLinkedListStep.Value;
            var newStepsList = CreateNewStepsList(vth);

            _linkedSteps = new LinkedList<WizardStep<TExecutionController>>(newStepsList);
            ResetCurrentLinkedListStepTo(currentStep);
        }

        private List<WizardStep<TExecutionController>> CreateNewStepsList(ViewTypesHolder vth)
        {
            var result = new List<WizardStep<TExecutionController>>(_linkedSteps);

            if (vth.ExcludeViewTypes != null)
                vth.ExcludeViewTypes.ForEach(x => result.RemoveAll(step => step.ViewType.Equals(x)));

            if (vth.IncludeViewTypes != null)
                AddBack(result, vth.IncludeViewTypes);

            return result;
        }

        private void AddBack(List<WizardStep<TExecutionController>> workingStepList, List<Type> viewTypes)
        {
            foreach (var vt in viewTypes)
            {
                var stepToAddBack = Steps.Where(x => x.ViewType == vt).FirstOrDefault();

                if (!workingStepList.Contains(stepToAddBack))
                {
                    if (stepToAddBack != null)
                    {
                        int indexOfStepToAddBack = Steps.IndexOf(stepToAddBack);
                        if (indexOfStepToAddBack == 0)
                        {
                            workingStepList.Insert(0, stepToAddBack);
                            continue;
                        }
                        else
                        {
                            var stepReinserted = false;
                            var countOfStepsToPreviousFoundStep = 1;
                            while (!stepReinserted)
                            {
                                var previousStep = Steps[indexOfStepToAddBack - countOfStepsToPreviousFoundStep];
                                for (int i = 0; i < workingStepList.Count; i++)
                                {
                                    if (workingStepList[i].ViewType == previousStep.ViewType)
                                    {
                                        workingStepList.Insert(i + 1, stepToAddBack);
                                        stepReinserted = true;
                                    }
                                }
                                countOfStepsToPreviousFoundStep++;
                            }
                        }
                    }
                }
            }
        }

        private void ResetCurrentLinkedListStepTo(WizardStep<TExecutionController> cacheCurrentStep)
        {
            CurrentLinkedListStep = _linkedSteps.First;
            while (CurrentLinkedListStep.Value != cacheCurrentStep)
            {
                CurrentLinkedListStep = CurrentLinkedListStep.Next;
            }
        }
    }
}