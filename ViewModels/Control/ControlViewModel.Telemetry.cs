using System;
using CommunityToolkit.Mvvm.ComponentModel;
using InstructConsole.Models.Common;
using InstructConsole.Models.Simulation;

namespace InstructConsole.ViewModels.Control;

partial class ControlViewModel
{
    // ── 시간 ───────────────────────────────────────────────────
    [ObservableProperty] private double _simulationTime;
    [ObservableProperty] private string _elapsedTime = "00:00:00";

    // ── 자선 운동 ──────────────────────────────────────────────
    [ObservableProperty] private double _heading;
    [ObservableProperty] private double _turnRate;
    [ObservableProperty] private double _speed;
    [ObservableProperty] private double _lateralSpeed;
    [ObservableProperty] private double _speedBow;
    [ObservableProperty] private double _speedStern;
    [ObservableProperty] private double _roll;
    [ObservableProperty] private double _pitch;
    [ObservableProperty] private double _latitude;
    [ObservableProperty] private double _longitude;

    // ── 조타 / 추진 ────────────────────────────────────────────
    [ObservableProperty] private double _rudderValue;
    [ObservableProperty] private double _rudderCommand;
    [ObservableProperty] private double _engineValuePort;
    [ObservableProperty] private double _engineValueStbd;
    [ObservableProperty] private double _engineCommandPort;
    [ObservableProperty] private double _engineCommandStbd;
    [ObservableProperty] private double _RPMPort;
    [ObservableProperty] private double _RPMStbd;
    [ObservableProperty] private double _pitchPort;
    [ObservableProperty] private double _pitchStbd;
    [ObservableProperty] private double _bowThruster;
    [ObservableProperty] private double _sternThruster;

    // ── 환경 ───────────────────────────────────────────────────
    [ObservableProperty] private double _windRelSpeed;
    [ObservableProperty] private double _windRelDir;
    [ObservableProperty] private double _waveHeight;
    [ObservableProperty] private double _waveDirection;
    [ObservableProperty] private double _currentDrift;
    [ObservableProperty] private double _currentSet;
    [ObservableProperty] private double _waterDepth;

    /// <summary>원본 <c>ConsoleUpdate</c> 의 표시 매핑.</summary>
    private void ApplyTelemetry(in InstData d)
    {
        SimulationTime = d.SimulationTime;
        ElapsedTime    = FormatElapsed(d.SimulationTime - d.TimeStart);

        Heading       = d.OwnshipHeading;
        TurnRate      = d.OwnTurningRate * 60.0;
        Speed         = ToKnots(d.OwnshipLongVel);
        LateralSpeed  = ToKnots(d.OwnshipLatVel);
        SpeedBow      = ToKnots(Get(d.LatVel, SimulationConstants.Bow));
        SpeedStern    = ToKnots(Get(d.LatVel, SimulationConstants.Stern));
        Roll          = d.OwnshipRoll;
        Pitch         = d.OwnshipPitch;
        Latitude      = d.GPSLatLon.Latitude;
        Longitude     = d.GPSLatLon.Longitude;

        RudderValue        = Get(d.RudderValue,  0);
        RudderCommand      = Get(d.RudderCommand, 0);
        EngineValuePort    = Get(d.EngineValue,   SimulationConstants.Port);
        EngineValueStbd    = Get(d.EngineValue,   SimulationConstants.Stbd);
        EngineCommandPort  = Get(d.EngineCommand, SimulationConstants.Port);
        EngineCommandStbd  = Get(d.EngineCommand, SimulationConstants.Stbd);
        RPMPort            = Get(d.RPM,           SimulationConstants.Port);
        RPMStbd            = Get(d.RPM,           SimulationConstants.Stbd);
        PitchPort          = Get(d.Pitch,         SimulationConstants.Port);
        PitchStbd          = Get(d.Pitch,         SimulationConstants.Stbd);
        BowThruster        = Get(d.ThrusterThrust, SimulationConstants.Bow);
        SternThruster      = Get(d.ThrusterThrust, SimulationConstants.Stern);

        WindRelSpeed  = ToKnots(d.WindRelSpeed);
        WindRelDir    = d.WindRelDir;
        WaveHeight    = d.WaveHeight;
        WaveDirection = d.WaveDirection;
        CurrentDrift  = ToKnots(d.CurrentDrift);
        CurrentSet    = d.CurrentSet;
        WaterDepth    = d.WaterDepth;
    }

    private static double ToKnots(double mps) => mps * 3600.0 / SimulationConstants.NMile;

    private static double Get(double[]? array, int index) =>
        array is not null && index < array.Length ? array[index] : 0.0;

    private static string FormatElapsed(double seconds)
    {
        var ts = TimeSpan.FromSeconds(Math.Max(0.0, seconds));
        return $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
    }
}
