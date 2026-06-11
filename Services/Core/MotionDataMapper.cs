using InstructConsole.Models.Common;
using InstructConsole.Models.Motion;
using InstructConsole.Models.Simulation;

namespace InstructConsole.Services.Core;

/// <summary>
/// 물리 수리 계산기 결과(<see cref="Math2InstData"/>)를 <see cref="InstData"/>에 반영한다.
/// 원본 <c>Instructor::UpdateMotionData</c> 직접 포팅(자선/추진/환경 갱신).
/// </summary>
/// <remarks>
/// 주의: InstData의 고정 배열 필드(RudderValue/RPM 등)는 물리 계산기가 덮어쓰므로
/// (FromBytes 역직렬화에서 자동 갱신됨). 교통선(TShip) 갱신 및 Datum 연동 후 추가 예정(원본 1746~1811줄).
/// </remarks>
public static class MotionDataMapper
{
    private const double ToRad = System.Math.PI / 180.0;
    private const double ToDeg = 180.0 / System.Math.PI;

    /// <summary>자선/추진/환경 운동 결과를 적용. (원본 UpdateMotionData 1642~1740줄)</summary>
    public static void ApplyOwnship(ref InstData data, in Math2InstData m)
    {
        if (m.IsFinish)
        {
            data.IsFinish = true;
        }

        data.IsAccident = m.IsCollision || m.IsGrounding;

        data.OwnshipPos.X = m.Position.Y;   // East
        data.OwnshipPos.Y = m.Position.X;   // North
        data.OwnshipPos.Z = m.Position.Z;
        data.LatLon.Latitude = m.Latitude;
        data.LatLon.Longitude = m.Longitude;
        data.GPSLatLon.Latitude = m.GPSLat;
        data.GPSLatLon.Longitude = m.GPSLon;
        data.OwnshipHeading = m.Heading;
        data.OwnshipPitch = m.PitchAngle;
        data.OwnshipRoll = m.RollAngle;
        data.OwnshipLatVel = m.SwayVel;
        data.OwnshipLongVel = m.SurgeVel;
        data.OwnTurningRate = m.YawVel;

        data.WaterDepth = m.WaterDepth;
        data.WaveHeight = m.WaveHeight;
        data.WaveDirection = m.WaveDir;
        data.WindSpeed = m.WindSpeed;
        data.WindDir = m.WindDir;
        data.CurrentSet = m.CurrentDir;
        data.CurrentDrift = m.CurrentSpeed;
        data.HeightTide = m.CurrentHeight;

        // 상대풍 계산 (원본 1682~1692줄)
        double uw = -m.SurgeVel - m.WindSpeed * System.Math.Cos((m.WindDir - m.Heading) * ToRad);
        double vw = -m.SwayVel - m.WindSpeed * System.Math.Sin((m.WindDir - m.Heading) * ToRad);
        data.WindRelSpeed = System.Math.Sqrt(uw * uw + vw * vw);
        if (data.WindRelSpeed > 0.1)
        {
            data.WindRelDir = System.Math.Atan2(-vw, -uw) * ToDeg;
            if (data.WindRelDir < 0.0)
            {
                data.WindRelDir += 360.0;
            }
        }

        // 정수부위 0~360 정규화 (원본 1694~1699줄)
        int head = (int)data.OwnshipHeading;
        double frac = data.OwnshipHeading - head;
        data.OwnshipHeading = (head % 360) + frac;
        if (data.OwnshipHeading < 0.0)
        {
            data.OwnshipHeading += 360.0;
        }

        if (!data.IsFailGyroFail)
        {
            data.GyroHeading = data.OwnshipHeading;
        }

        data.RudderValue[0] = m.RudderAngle[0];
        data.RudderValue[1] = m.RudderAngle[1];

        for (int i = 0; i < 2; i++)
        {
            data.RPM[i] = m.RPM[i];
            data.DieselRPM[i] = m.RPMDiesel[i];
            data.TurbineRPM[i] = m.RPMTurbine[i];
            data.EngineValue[i] = m.EngineVal[i];
            data.ThrusterThrust[i] = m.Thruster[i];
            data.Pitch[i] = m.Pitch[i];
            data.FuelTendency[i] = m.FuelTendency[i];
            data.AnchorPos[i].X = m.AnchorPoint[i].Y;   // East
            data.AnchorPos[i].Y = m.AnchorPoint[i].X;   // North
            data.AnchLength[i] = m.ChainLength[i];
            data.DieselShaft[i] = m.ShaftDiesel[i];
            data.TurbineShaft[i] = m.ShaftTurbine[i];
            data.IsDieselRun[i] = m.IsDieselRun[i];
            data.IsTurbineRun[i] = m.IsTurbineRun[i];
            data.IsClutchDieselAck[i] = m.IsClutchDiesel[i];
            data.IsClutchTurbineAck[i] = m.IsClutchTurbine[i];
        }

        // 단일 추진이면 STBD = PORT 복사 (원본 1727~1740줄)
        if (!data.IsTwinEngine)
        {
            data.RPM[SimulationConstants.Stbd] = data.RPM[SimulationConstants.Port];
            data.DieselRPM[SimulationConstants.Stbd] = data.DieselRPM[SimulationConstants.Port];
            data.TurbineRPM[SimulationConstants.Stbd] = data.TurbineRPM[SimulationConstants.Port];
            data.EngineValue[SimulationConstants.Stbd] = data.EngineValue[SimulationConstants.Port];
            data.Pitch[SimulationConstants.Stbd] = data.Pitch[SimulationConstants.Port];
            data.DieselShaft[SimulationConstants.Stbd] = data.DieselShaft[SimulationConstants.Port];
            data.TurbineShaft[SimulationConstants.Stbd] = data.TurbineShaft[SimulationConstants.Port];
            data.IsDieselRun[SimulationConstants.Stbd] = data.IsDieselRun[SimulationConstants.Port];
            data.IsTurbineRun[SimulationConstants.Stbd] = data.IsTurbineRun[SimulationConstants.Port];
            data.IsClutchDieselAck[SimulationConstants.Stbd] = m.IsClutchDiesel[SimulationConstants.Port];
            data.IsClutchTurbineAck[SimulationConstants.Stbd] = m.IsClutchTurbine[SimulationConstants.Port];
        }

        // TODO(Datum 연동 후): 교통선(TShip)/예인선 깃발/상태 갱신 (원본 1746~1811줄)
    }
}
