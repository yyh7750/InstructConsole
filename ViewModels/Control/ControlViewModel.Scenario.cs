using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace InstructConsole.ViewModels.Control;

partial class ControlViewModel
{
    /// <summary>선택 가능한 시나리오 ID 목록(DB).</summary>
    public ObservableCollection<string> ScenarioIds { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadScenarioCommand))]
    private string? _selectedScenarioId;

    [ObservableProperty] private string _scenarioStatus = string.Empty;

    private bool CanUseScenario() => _scenarioLoader is not null;

    /// <summary>DB에서 시나리오 목록을 새로고침한다(연결 실패는 상태로 보고).</summary>
    [RelayCommand(CanExecute = nameof(CanUseScenario))]
    private void RefreshScenarios()
    {
        try
        {
            ScenarioIds.Clear();
            foreach (string id in _scenarioLoader!.GetScenarioIds())
                ScenarioIds.Add(id);
            ScenarioStatus = $"시나리오 {ScenarioIds.Count}개";
        }
        catch (Exception ex)
        {
            ScenarioStatus = "DB 연결 실패: " + ex.Message;
        }
    }

    /// <summary>선택한 시나리오를 엔진에 적용한다.</summary>
    [RelayCommand(CanExecute = nameof(CanLoadScenario))]
    private void LoadScenario()
    {
        try
        {
            bool loaded = _scenarioLoader!.Load(SelectedScenarioId!);
            ScenarioStatus = loaded ? $"'{SelectedScenarioId}' 로드됨" : "시나리오를 찾을 수 없음";
        }
        catch (Exception ex)
        {
            ScenarioStatus = "로드 실패: " + ex.Message;
        }
    }

    private bool CanLoadScenario() => _scenarioLoader is not null && SelectedScenarioId is not null;
}
