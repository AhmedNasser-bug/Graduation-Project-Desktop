using System;
using NephroEdge.Desktop.Infrastructure;

namespace NephroEdge.Desktop.ViewModels;

/// <summary>
/// Coordinates the first-run 4-step interactive clinical tutorial:
/// 1) Add Patient & Reports -> 2) Analysis Dashboard -> 3) Machine Settings -> 4) Prescribe Drug & ML Risk.
/// </summary>
public sealed class TutorialCoachViewModel : ObservableObject
{
    private readonly Action<WorkspaceTab> _navigateToTab;

    private bool _isVisible;
    private int _currentStep = 1;
    private bool _step1Completed;
    private bool _step2Completed;
    private bool _step3Completed;
    private bool _step4Completed;

    public TutorialCoachViewModel(Action<WorkspaceTab> navigateToTab)
    {
        _navigateToTab = navigateToTab ?? throw new ArgumentNullException(nameof(navigateToTab));

        NextStepCommand = new RelayCommand(ExecuteNextStep);
        PreviousStepCommand = new RelayCommand(ExecutePreviousStep);
        DismissCommand = new RelayCommand(() => IsVisible = false);
        RestartCommand = new RelayCommand(ExecuteRestart);
        GoToStepCommand = new RelayCommand(ExecuteGoToStep);
    }

    public RelayCommand NextStepCommand { get; }
    public RelayCommand PreviousStepCommand { get; }
    public RelayCommand DismissCommand { get; }
    public RelayCommand RestartCommand { get; }
    public RelayCommand GoToStepCommand { get; }

    public bool IsVisible
    {
        get => _isVisible;
        set => SetProperty(ref _isVisible, value);
    }

    public int CurrentStep
    {
        get => _currentStep;
        private set
        {
            int clamped = Math.Clamp(value, 1, 4);
            if (SetProperty(ref _currentStep, clamped))
            {
                RaiseStepProperties();
            }
        }
    }

    public bool Step1Completed
    {
        get => _step1Completed;
        private set
        {
            if (SetProperty(ref _step1Completed, value))
            {
                OnPropertyChanged(nameof(AllStepsCompleted));
            }
        }
    }

    public bool Step2Completed
    {
        get => _step2Completed;
        private set
        {
            if (SetProperty(ref _step2Completed, value))
            {
                OnPropertyChanged(nameof(AllStepsCompleted));
            }
        }
    }

    public bool Step3Completed
    {
        get => _step3Completed;
        private set
        {
            if (SetProperty(ref _step3Completed, value))
            {
                OnPropertyChanged(nameof(AllStepsCompleted));
            }
        }
    }

    public bool Step4Completed
    {
        get => _step4Completed;
        private set
        {
            if (SetProperty(ref _step4Completed, value))
            {
                OnPropertyChanged(nameof(AllStepsCompleted));
            }
        }
    }

    public bool AllStepsCompleted => Step1Completed && Step2Completed && Step3Completed && Step4Completed;

    public bool IsStep1Active => CurrentStep == 1;
    public bool IsStep2Active => CurrentStep == 2;
    public bool IsStep3Active => CurrentStep == 3;
    public bool IsStep4Active => CurrentStep == 4;
    public bool CanGoBack => CurrentStep > 1;

    public string StepCounterText => $"QUICK START  ·  STEP {CurrentStep} OF 4";

    public string CurrentTitle => CurrentStep switch
    {
        1 => "Add your first patient & lab reports",
        2 => "Review the analysis dashboard",
        3 => "Configure dialysis machine data",
        4 => "Prescribe a medication & inspect ML risk",
        _ => "Quick Start"
    };

    public string CurrentInstruction => CurrentStep switch
    {
        1 => "Enter patient details and initial lab results below (or click 'Fill Sample Patient'), then save to store them locally.",
        2 => "Switch between Blood Reports and Session History to inspect live trends. Add new lab readings anytime with one click.",
        3 => "Set target dry weight, dialyzer, flow rates, and dialysate mix — or load standard defaults and save to the machine.",
        4 => "Select a medication and kidney function level to run the live ML risk score. Click 'Show Explanation' only when you want full clinical details.",
        _ => string.Empty
    };

    public string PrimaryButtonText => CurrentStep switch
    {
        4 => "Finish Guide ✓",
        _ => "Next Step →"
    };

    public void ActivateFirstRun()
    {
        IsVisible = true;
        CurrentStep = 1;
    }

    public void SyncStepFromTab(WorkspaceTab tab)
    {
        int mapped = tab switch
        {
            WorkspaceTab.PatientIntake => 1,
            WorkspaceTab.PatientAnalytics => 2,
            WorkspaceTab.MachineSettings => 3,
            WorkspaceTab.PrescribeRisk => 4,
            _ => _currentStep
        };

        if (mapped == 2 && Step1Completed)
        {
            Step2Completed = true;
        }

        CurrentStep = mapped;
    }

    public void MarkStepCompleted(int stepNumber, bool autoAdvance = false)
    {
        switch (stepNumber)
        {
            case 1:
                Step1Completed = true;
                break;
            case 2:
                Step2Completed = true;
                break;
            case 3:
                Step3Completed = true;
                break;
            case 4:
                Step4Completed = true;
                break;
        }

        if (autoAdvance && IsVisible && stepNumber < 4)
        {
            GoToStep(stepNumber + 1);
        }
    }

    public void GoToStep(int stepNumber)
    {
        CurrentStep = stepNumber;
        WorkspaceTab target = CurrentStep switch
        {
            1 => WorkspaceTab.PatientIntake,
            2 => WorkspaceTab.PatientAnalytics,
            3 => WorkspaceTab.MachineSettings,
            4 => WorkspaceTab.PrescribeRisk,
            _ => WorkspaceTab.PatientIntake
        };
        _navigateToTab(target);
    }

    private void ExecuteNextStep()
    {
        if (CurrentStep >= 4)
        {
            Step4Completed = true;
            IsVisible = false;
            return;
        }

        if (CurrentStep == 2)
        {
            Step2Completed = true;
        }

        GoToStep(CurrentStep + 1);
    }

    private void ExecutePreviousStep()
    {
        if (CurrentStep > 1)
        {
            GoToStep(CurrentStep - 1);
        }
    }

    private void ExecuteRestart()
    {
        Step1Completed = false;
        Step2Completed = false;
        Step3Completed = false;
        Step4Completed = false;
        IsVisible = true;
        GoToStep(1);
    }

    private void ExecuteGoToStep(object? parameter)
    {
        if (parameter is int step)
        {
            GoToStep(step);
        }
        else if (parameter is string text && int.TryParse(text, out int parsed))
        {
            GoToStep(parsed);
        }
    }

    private void RaiseStepProperties()
    {
        OnPropertyChanged(nameof(IsStep1Active));
        OnPropertyChanged(nameof(IsStep2Active));
        OnPropertyChanged(nameof(IsStep3Active));
        OnPropertyChanged(nameof(IsStep4Active));
        OnPropertyChanged(nameof(CanGoBack));
        OnPropertyChanged(nameof(StepCounterText));
        OnPropertyChanged(nameof(CurrentTitle));
        OnPropertyChanged(nameof(CurrentInstruction));
        OnPropertyChanged(nameof(PrimaryButtonText));
    }
}
