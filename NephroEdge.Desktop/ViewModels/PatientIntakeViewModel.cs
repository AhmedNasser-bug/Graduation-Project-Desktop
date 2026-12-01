using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using NephroEdge.Desktop.Bootstrap;
using NephroEdge.Desktop.Infrastructure;
using Persistence_Unit.Entities;
using Persistence_Unit.Interfaces;
using Services_Unit.Core.Interfaces;

namespace NephroEdge.Desktop.ViewModels;

/// <summary>
/// Core Task 1 ViewModel: Add a new patient and store demographics, dry weight,
/// vascular access, initial blood reports, and baseline session readings in 3NF SQLite.
/// </summary>
public sealed class PatientIntakeViewModel : ObservableObject
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly Action<string, bool>? _onPatientSaved;
    private readonly Action<string>? _onOpenPatientAnalysis;

    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _dateOfBirth = "1972-04-15";
    private string _selectedSex = "Female";
    private string _heightCmText = "164";
    private string _dryWeightKgText = "72.1";
    private string _selectedAccessType = "AV Fistula";
    private string _selectedIsolation = "Standard";
    private string _bedNumber = "BED-01";

    // Initial Blood Reports & Session Baseline
    private string _previousPotassiumText = "5.2";
    private string _latestPotassiumText = "6.5";
    private string _hemoglobinText = "9.6";
    private string _preSystolicBpText = "140";
    private string _preDiastolicBpText = "86";
    private string _currentSystolicBpText = "84";
    private string _currentDiastolicBpText = "52";
    private string _targetUfMlText = "2800";

    private string _statusMessage = string.Empty;
    private bool _isError;
    private string? _lastSavedPatientId;

    public PatientIntakeViewModel(
        IServiceScopeFactory scopeFactory,
        Action<string, bool>? onPatientSaved = null,
        Action<string>? onOpenPatientAnalysis = null)
    {
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        _onPatientSaved = onPatientSaved;
        _onOpenPatientAnalysis = onOpenPatientAnalysis;

        SavePatientCommand = new RelayCommand(ExecuteSavePatient);
        FillSamplePatientCommand = new RelayCommand(ExecuteFillSamplePatient);
        ClearFormCommand = new RelayCommand(ExecuteClearForm);
        OpenPatientAnalysisCommand = new RelayCommand(ExecuteOpenPatientAnalysis);
    }

    public IReadOnlyList<string> SexOptions { get; } = new[] { "Female", "Male" };
    public IReadOnlyList<string> AccessOptions { get; } = new[] { "AV Fistula", "AV Graft", "Central Catheter" };
    public IReadOnlyList<string> IsolationOptions { get; } = new[] { "Standard", "HBV+ Isolation" };

    public ObservableCollection<PatientSummaryView> StoredPatients { get; } = new();

    public RelayCommand SavePatientCommand { get; }
    public RelayCommand FillSamplePatientCommand { get; }
    public RelayCommand ClearFormCommand { get; }
    public RelayCommand OpenPatientAnalysisCommand { get; }

    public bool HasNoPatients => StoredPatients.Count == 0;
    public bool HasStoredPatients => StoredPatients.Count > 0;
    public bool CanJumpToAnalysis => !string.IsNullOrWhiteSpace(_lastSavedPatientId) || StoredPatients.Count > 0;

    public string StoredPatientsCountText => StoredPatients.Count switch
    {
        0 => "Empty clinic workspace — ready for Patient #1",
        1 => "1 patient stored locally",
        _ => $"{StoredPatients.Count} patients stored locally"
    };

    public string FirstName { get => _firstName; set => SetProperty(ref _firstName, value); }
    public string LastName { get => _lastName; set => SetProperty(ref _lastName, value); }
    public string DateOfBirth { get => _dateOfBirth; set => SetProperty(ref _dateOfBirth, value); }
    public string SelectedSex { get => _selectedSex; set => SetProperty(ref _selectedSex, value); }
    public string HeightCmText { get => _heightCmText; set => SetProperty(ref _heightCmText, value); }
    public string DryWeightKgText { get => _dryWeightKgText; set => SetProperty(ref _dryWeightKgText, value); }
    public string SelectedAccessType { get => _selectedAccessType; set => SetProperty(ref _selectedAccessType, value); }
    public string SelectedIsolation { get => _selectedIsolation; set => SetProperty(ref _selectedIsolation, value); }
    public string BedNumber { get => _bedNumber; set => SetProperty(ref _bedNumber, value); }

    public string PreviousPotassiumText { get => _previousPotassiumText; set => SetProperty(ref _previousPotassiumText, value); }
    public string LatestPotassiumText { get => _latestPotassiumText; set => SetProperty(ref _latestPotassiumText, value); }
    public string HemoglobinText { get => _hemoglobinText; set => SetProperty(ref _hemoglobinText, value); }
    public string PreSystolicBpText { get => _preSystolicBpText; set => SetProperty(ref _preSystolicBpText, value); }
    public string PreDiastolicBpText { get => _preDiastolicBpText; set => SetProperty(ref _preDiastolicBpText, value); }
    public string CurrentSystolicBpText { get => _currentSystolicBpText; set => SetProperty(ref _currentSystolicBpText, value); }
    public string CurrentDiastolicBpText { get => _currentDiastolicBpText; set => SetProperty(ref _currentDiastolicBpText, value); }
    public string TargetUfMlText { get => _targetUfMlText; set => SetProperty(ref _targetUfMlText, value); }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public bool IsError
    {
        get => _isError;
        private set => SetProperty(ref _isError, value);
    }

    public void RefreshStoredPatients()
    {
        using var scope = _scopeFactory.CreateScope();
        var patientService = scope.ServiceProvider.GetRequiredService<IPatientService>();
        IReadOnlyList<PatientSummaryView> list = patientService.GetAllPatientSummaries();

        StoredPatients.Clear();
        foreach (PatientSummaryView p in list)
        {
            StoredPatients.Add(p);
        }

        OnPropertyChanged(nameof(HasNoPatients));
        OnPropertyChanged(nameof(HasStoredPatients));
        OnPropertyChanged(nameof(CanJumpToAnalysis));
        OnPropertyChanged(nameof(StoredPatientsCountText));
    }

    private void ExecuteFillSamplePatient()
    {
        FirstName = "Amira";
        LastName = "El-Masry";
        DateOfBirth = "1969-03-18";
        SelectedSex = "Female";
        HeightCmText = "162";
        DryWeightKgText = "72.1";
        SelectedAccessType = "AV Fistula";
        SelectedIsolation = "HBV+ Isolation";
        BedNumber = "BED-01";
        PreviousPotassiumText = "5.2";
        LatestPotassiumText = "6.5";
        HemoglobinText = "9.6";
        PreSystolicBpText = "140";
        PreDiastolicBpText = "86";
        CurrentSystolicBpText = "84";
        CurrentDiastolicBpText = "52";
        TargetUfMlText = "2800";
        IsError = false;
        StatusMessage = "Sample patient & lab report filled — click 'Save Patient & Reports' to store.";
    }

    private void ExecuteClearForm()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        DateOfBirth = "1972-04-15";
        SelectedSex = "Female";
        HeightCmText = "164";
        DryWeightKgText = string.Empty;
        SelectedAccessType = "AV Fistula";
        SelectedIsolation = "Standard";
        BedNumber = "BED-01";
        PreviousPotassiumText = string.Empty;
        LatestPotassiumText = string.Empty;
        HemoglobinText = string.Empty;
        PreSystolicBpText = string.Empty;
        PreDiastolicBpText = string.Empty;
        CurrentSystolicBpText = string.Empty;
        CurrentDiastolicBpText = string.Empty;
        TargetUfMlText = string.Empty;
        IsError = false;
        StatusMessage = string.Empty;
    }

    private void ExecuteSavePatient()
    {
        string first = FirstName.Trim();
        string last = LastName.Trim();
        if (string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last))
        {
            IsError = true;
            StatusMessage = "Please enter both First Name and Last Name.";
            return;
        }

        if (!TryParsePositive(DryWeightKgText, out double dryWeightKg) || dryWeightKg < 25.0 || dryWeightKg > 250.0)
        {
            IsError = true;
            StatusMessage = "Enter a valid dry weight between 25 and 250 kg.";
            return;
        }

        if (!TryParsePositive(HeightCmText, out double heightCm) || heightCm < 100.0 || heightCm > 230.0)
        {
            heightCm = 165.0;
        }

        string dob = DateOnly.TryParse(DateOfBirth.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly parsedDob)
            ? parsedDob.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            : "1972-04-15";

        string sexCode = string.Equals(SelectedSex, "Male", StringComparison.OrdinalIgnoreCase) ? "M" : "F";
        long isolation = string.Equals(SelectedIsolation, "HBV+ Isolation", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        string accessTypeDb = SelectedAccessType switch
        {
            "AV Graft" => "AV_Graft",
            "Central Catheter" => "Tunneled_CVC",
            _ => "AV_Fistula"
        };

        string suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        string patientId = $"PT-{suffix}";
        string mrn = $"MRN-{suffix}";
        string nowUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var patientRepo = scope.ServiceProvider.GetRequiredService<IPatientRepository>();
            var labRepo = scope.ServiceProvider.GetRequiredService<ILabRepository>();
            var sessionRepo = scope.ServiceProvider.GetRequiredService<ISessionRepository>();

            patientRepo.InsertPatient(new PatientRecord(
                PatientId: patientId,
                MedicalRecordNumber: mrn,
                FirstName: first,
                MiddleName: string.Empty,
                LastName: last,
                DateOfBirth: dob,
                BiologicalSex: sexCode,
                HeightCm: heightCm,
                BloodType: "A+",
                DialysisStartDate: DateTime.UtcNow.AddMonths(-6).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                PrimaryEtiologyCode: "N18.6",
                AttendingDoctorId: ClinicWorkspaceBootstrap.DefaultDoctorStaffId,
                HepatitisBStatus: isolation,
                IsolationRequired: isolation,
                IsActive: 1,
                CreatedAtUtc: nowUtc,
                UpdatedAtUtc: nowUtc));

            patientRepo.AppendDryWeightHistory(new DryWeightHistoryRecord(
                DryWeightHistoryId: 0,
                PatientId: patientId,
                TargetDryWeightKg: dryWeightKg,
                EffectiveFromUtc: nowUtc,
                EffectiveToUtc: null,
                IsCurrent: 1,
                PrescribedByDoctorId: ClinicWorkspaceBootstrap.DefaultDoctorStaffId,
                ClinicalRationale: "Initial patient intake dry weight"));

            patientRepo.AppendVascularAccessHistory(new VascularAccessHistoryRecord(
                AccessHistoryId: 0,
                PatientId: patientId,
                AccessType: accessTypeDb,
                AnatomicalSite: "Left_Forearm_Radiocephalic",
                MaxBloodFlowRateMlMin: 400.0,
                EffectiveFromUtc: nowUtc,
                EffectiveToUtc: null,
                IsCurrent: 1,
                AssessedByStaffId: ClinicWorkspaceBootstrap.DefaultDoctorStaffId));

            // Baseline dialysis prescription required by DialysisSessions FK
            string rxId = $"RX-{suffix}";
            patientRepo.InsertPrescription(new DialysisPrescriptionRecord(
                PrescriptionId: rxId,
                PatientId: patientId,
                DialyzerMembraneModel: "FX-80",
                SurfaceAreaM2: 1.8,
                TargetDurationMinutes: 240.0,
                PrescribedBloodFlowMlMin: 350.0,
                PrescribedDialysateFlowMlMin: 500.0,
                DialysatePotassiumMeqL: 2.0,
                DialysateCalciumMeqL: 1.25,
                DialysateSodiumMeqL: 138.0,
                DialysateBicarbonateMeqL: 32.0,
                AnticoagulantRxNormCui: "5224",
                AnticoagulantBolusUnits: 1500.0,
                AnticoagulantHourlyUnits: 500.0,
                IsCurrent: 1,
                PrescribedByDoctorId: ClinicWorkspaceBootstrap.DefaultDoctorStaffId,
                EffectiveFromUtc: nowUtc));

            // Save Initial Blood Reports (Potassium trend + Hemoglobin)
            int reportsSaved = 0;
            if (TryParsePositive(PreviousPotassiumText, out double prevK))
            {
                string orderId1 = $"ORD-K1-{suffix}";
                string t1 = DateTime.UtcNow.AddDays(-7).ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
                labRepo.InsertLabOrder(new LabOrderRecord(orderId1, patientId, null, ClinicWorkspaceBootstrap.DefaultDoctorStaffId, t1, "Pre-Dialysis", "Electrolytes", "Resulted"));
                labRepo.InsertLabResult(new LabResultRecord($"RES-K1-{suffix}", orderId1, patientId, "2823-3", prevK, prevK > 6.0 ? "Critical" : prevK > 5.5 ? "High" : "Normal", 1, t1));
                reportsSaved++;
            }

            if (TryParsePositive(LatestPotassiumText, out double latestK))
            {
                string orderId2 = $"ORD-K2-{suffix}";
                string t2 = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
                labRepo.InsertLabOrder(new LabOrderRecord(orderId2, patientId, null, ClinicWorkspaceBootstrap.DefaultDoctorStaffId, t2, "Pre-Dialysis", "Electrolytes", "Resulted"));
                labRepo.InsertLabResult(new LabResultRecord($"RES-K2-{suffix}", orderId2, patientId, "2823-3", latestK, latestK > 6.0 ? "Critical" : latestK > 5.5 ? "High" : "Normal", 1, t2));
                reportsSaved++;
            }

            if (TryParsePositive(HemoglobinText, out double hb))
            {
                string orderIdHb = $"ORD-HB-{suffix}";
                string tHb = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
                labRepo.InsertLabOrder(new LabOrderRecord(orderIdHb, patientId, null, ClinicWorkspaceBootstrap.DefaultDoctorStaffId, tHb, "Pre-Dialysis", "Anemia Panel", "Resulted"));
                labRepo.InsertLabResult(new LabResultRecord($"RES-HB-{suffix}", orderIdHb, patientId, "718-7", hb, hb < 10.0 ? "Low" : "Normal", 1, tHb));
                reportsSaved++;
            }

            // Save Baseline Session & Vitals so Analysis & ML Risk have real session measurements
            long preSbp = TryParseLong(PreSystolicBpText, 138);
            long preDbp = TryParseLong(PreDiastolicBpText, 84);
            long curSbp = TryParseLong(CurrentSystolicBpText, preSbp - 10);
            long curDbp = TryParseLong(CurrentDiastolicBpText, preDbp - 6);
            double ufMl = TryParsePositive(TargetUfMlText, out double parsedUf) ? parsedUf : 2000.0;
            string bed = string.IsNullOrWhiteSpace(BedNumber) ? "BED-01" : BedNumber.Trim().ToUpperInvariant();

            string sessionId = $"SES-{suffix}";
            sessionRepo.InsertSession(new DialysisSessionRecord(
                SessionId: sessionId,
                PatientId: patientId,
                PrescriptionId: rxId,
                AssignedNurseId: ClinicWorkspaceBootstrap.DefaultNurseStaffId,
                SupervisingDoctorId: ClinicWorkspaceBootstrap.DefaultDoctorStaffId,
                ChairOrBedNumber: bed,
                ShiftNumber: ClinicWorkspaceBootstrap.DefaultShiftNumber,
                SessionDate: ClinicWorkspaceBootstrap.DefaultShiftDate,
                StartTimeUtc: $"{ClinicWorkspaceBootstrap.DefaultShiftDate}T08:00:00Z",
                EndTimeUtc: null,
                SessionStatus: "InProgress",
                PreDialysisWeightKg: dryWeightKg + (ufMl / 1000.0),
                PreSystolicBp: preSbp,
                PreDiastolicBp: preDbp,
                PreHeartRateBpm: 78,
                PreTemperatureCelsius: 36.6,
                TargetUltrafiltrationMl: ufMl,
                PostDialysisWeightKg: null,
                PostSystolicBp: null,
                PostDiastolicBp: null,
                ActualUltrafiltrationMl: null,
                CalculatedSpKtV: null,
                CalculatedUrrPercent: null,
                SyncVersion: 1,
                LastModifiedUtc: nowUtc));

            sessionRepo.AppendTelemetryTick(new IntradialyticTelemetryRecord(
                TelemetryId: 0,
                SessionId: sessionId,
                RecordedAtUtc: $"{ClinicWorkspaceBootstrap.DefaultShiftDate}T09:45:00Z",
                ElapsedMinutes: 105,
                SystolicBp: curSbp,
                DiastolicBp: curDbp,
                HeartRateBpm: curSbp < 95 ? 104 : 78,
                BloodFlowRateMlMin: 350.0,
                DialysateFlowRateMlMin: 500.0,
                VenousPressureMmHg: 140.0,
                ArterialPressureMmHg: -145.0,
                TransmembranePressureMmHg: 88.0,
                UltrafiltrationRateMlHr: Math.Round(ufMl / 4.0, 1),
                CumulativeUfRemovedMl: Math.Round(ufMl * 0.45, 1),
                DialysateConductivityMsCm: 13.8,
                DialysateTemperatureCelsius: 36.5));

            _lastSavedPatientId = patientId;
            RefreshStoredPatients();

            IsError = false;
            StatusMessage = $"Saved {first} {last} with {reportsSaved} blood report(s) and session vitals.";
            _onPatientSaved?.Invoke(patientId, false);
        }
        catch (Exception ex)
        {
            IsError = true;
            StatusMessage = $"Could not save patient: {ex.Message}";
        }
    }

    private void ExecuteOpenPatientAnalysis(object? parameter)
    {
        string? targetId = parameter as string ?? _lastSavedPatientId ?? (StoredPatients.Count > 0 ? StoredPatients[0].PatientId : null);
        if (!string.IsNullOrWhiteSpace(targetId))
        {
            _onOpenPatientAnalysis?.Invoke(targetId);
        }
    }

    private static bool TryParsePositive(string? text, out double value)
    {
        if (!string.IsNullOrWhiteSpace(text) &&
            double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value) &&
            double.IsFinite(value) && value > 0.0)
        {
            return true;
        }

        value = 0.0;
        return false;
    }

    private static long TryParseLong(string? text, long fallback)
    {
        if (!string.IsNullOrWhiteSpace(text) &&
            long.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long parsed) &&
            parsed > 20 && parsed < 280)
        {
            return parsed;
        }

        return fallback;
    }
}
