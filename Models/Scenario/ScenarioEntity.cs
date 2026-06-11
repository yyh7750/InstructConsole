using System;

namespace InstructConsole.Models.Scenario;

/// <summary>
/// 시나리오 DB 레코드. 원본 <c>CScenarioSet</c>([Scenario] 테이블, RFX 컬럼) 대응.
/// </summary>
public sealed record ScenarioEntity(
    string ScenarioID,        // [ScenarioID] (조회 키)
    string ShipName,          // [ShipName] (자선)
    string Comment,           // [Comment]
    string HarborName,        // [HarborName]
    string PositionName,      // [PositionName]
    double TimeInterval,      // [TimeInterval]
    int SaveStep,             // [SaveStep]
    int SimSpeed,             // [SimSpeed]
    DateTime StartTime,       // [StartTime]
    DateTime RecordTime,      // [RecordTime]
    bool ControlMode,         // [ControlMode]
    int Weather,              // [Weather]
    double Visibility,        // [Visibility]
    int DayCondition,         // [DayCondition]
    bool WindControl,         // [WindControl]
    double WindDir,           // [WindDir]
    double WindSpeed,         // [WindSpeed]
    bool WindNoise,           // [WindNoise]
    bool WaveControl,         // [WaveControl]
    double WaveDir,           // [WaveDir]
    double WaveHeight,        // [WaveHeight]
    string WaveFile,          // [WaveFile]
    bool CurrentControl,      // [CurrentControl]
    double CurrentDir,        // [CurrentDir]
    double CurrentSpeed,      // [CurrentSpeed]
    double CurrentHeight,     // [CurrentHeight]
    string CurrentFile,       // [CurrentFile]
    bool DepthControl,        // [DepthControl]
    double Depth,             // [Depth]
    double EnginePort,        // [EnginePort]
    double EngineStbd,        // [EngineStbd]
    int EngineMode,           // [EngineMode]
    int EngineSel);           // [EngineSel]
