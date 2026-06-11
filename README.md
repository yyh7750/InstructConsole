# InstructConsole (WPF 기술이전)

기존 MFC 프로젝트 `_Navigation/InstructConsole` 를 WPF로 기술이전하는 프로젝트.

- **대상 프레임워크**: .NET 9 (Visual Studio 2022 호환)
- **MVVM 프레임워크**: [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)
- **솔루션 레이아웃**: 단일 프로젝트 + 기능별 폴더

## 폴더 구조 규칙

레이어(Models/Services/ViewModels/Views/Controls)로 1차 분류하고,
각 레이어 내부는 **기능(도메인) 단위**로 모듈을 나눈다.
(예: `Services/Scenario`, `Services/Replay` — 기술 계층명이 아닌 기능명 사용)

```
InstructConsole/
├── Models/                  # 공유 데이터 계약 = 마샬링 구조체 ([StructLayout]) ✅ 완료
│   ├── Common/              # 공용 값 타입: Position3D/Position2D/LatLon/SimulationConstants
│   ├── Ship/                # 선박 공용: ShipFlag/ShipShape/ShipGun/MooringLine/LynxParking
│   ├── Tug/                 # 예인선: TugWinchInfo/TugWinchCommand/WinchPoint
│   ├── Ais/                 # AIS: AisInfo
│   ├── OwnShip/             # 자선 종합: OwnShipData
│   ├── Traffic/             # 교통선: TrafficShip(TShip)/MmuTrafficShip/StrTrafficShip/TrafficShipControl
│   ├── Simulation/          # 핵심 집합체: InstData/MmuInstData/StrInstData (C++ 공유 계약)
│   ├── Bridge/              # BridgeIOS 프로토콜: BridgeToIosData/IosToBridgeData/Bios* ✅
│   └── Motion/              # 물리(Math) 프로토콜: Inst2MathData(송신)/Math2InstData(수신)+sub ✅
│
├── Services/                # 통신 / 파일 / 외부 의존
│   ├── Marshalling/         # StructConverter: 구조체 ↔ byte[] (IPC 직렬화) ✅
│   ├── Network/             # IUdpChannel/UdpChannel + NetworkOptions: 비동기 UDP 전송 기반 (CUDPSocket) ✅
│   ├── Pcb/                 # PCB Bridge 소켓 (CPCBSock)
│   ├── Ios/                 # IBridgeIosService/BridgeIosService: BridgeIOS 양방향 (CBridgeIOSSocket) ✅
│   ├── Ais/                 # AIS 소켓 (CAISSocket)
│   ├── Ecdis/               # ECDIS 소켓
│   ├── SearchLight/         # 서치라이트 소켓
│   ├── Flag/                # 신호기 소켓
│   ├── Scenario/            # 시나리오 저장/불러오기
│   ├── Replay/              # 리플레이 로그
│   └── License/             # HASP 라이선스
│
├── Core/                    # 시뮬레이션 엔진 (핵심)
│   ├── Instructor/IInstructor          # 엔진 + 생명주기 + 주기 루프 ✅
│   ├── IMotionSolver/MotionDataMapper  # 외부 물리 브리지 추상화 + 결과 매핑 ✅
│   ├── OperatorCommand/EnvironmentCommand/TrafficSnapshot   # 엔진 지령·스냅샷 DTO ✅
│   └── SimulationMode/IosType/PacketCode/SimulationStatus
│
├── ViewModels/              # 관찰 가능 (ObservableObject 상속)
│   ├── Main/                # CInstructConsoleDlg
│   ├── Control/             # CControlDlg (가장 큼) — 텔레메트리/게이지/지령/리스트 ✅
│   ├── Environment/         # EnvironmentViewModel (Wave/Wind/Current/Depth) ✅
│   ├── Alarm/               # AlarmViewModel (고장/알람 주입) ✅
│   ├── Viewpoint/           # ViewpointViewModel (뷰포인트/줌) ✅
│   ├── Effects/             # OwnshipEffectsViewModel (자선 특수효과) ✅
│   ├── Anchor/              # AnchorViewModel (앵커, 읽기-back) ✅
│   ├── Gun/                 # OwnshipGunViewModel (자선 포 4문) ✅
│   ├── Light/               # LightViewModel + LightToggleViewModel (자선 등화, 읽기-back) ✅
│   ├── Engine/              # EngineViewModel + EngineSideViewModel (자선 엔진 PORT/STBD, 읽기-back) ✅
│   ├── Tug/                 # TugViewModel + TugItemViewModel (예인선 운용, 교통선 선택 연동) ✅
│   ├── Winch/               # WinchViewModel + WinchLineViewModel (계류삭/윈치, 초크 22) ✅
│   ├── Traffic/             # 교통선/예인선 리스트(TrafficListViewModel/Mapper/Row) ✅
│   ├── Tug/                 # 예인선
│   └── Scenario/            # 시나리오
│
├── Repository/              # 시뮬레이터 DB(ODBC) 읽기 — 원본 Library/Database 의 CRecordset 대응 🔶
│   ├── Db/                  # DatabaseOptions(SIM_ODBC 연결문자열) + IDbConnectionFactory/OdbcConnectionFactory ✅
│   ├── OwnShip/             # OwnShipEntity + IOwnShipRepository/OwnShipRepository ([OwnShip]) ✅
│   ├── Scenario/            # Scenario/ScenarioShipEntity + IScenarioRepository ([Scenario]/[ScenarioShips]) ✅
│   ├── ShipSpec/            # Hull/Engine/Rudder/Anchor/Chock/UpperStruct (테이블당 Entity+Interface+ODBC) ✅
│   └── ...                  # Propeller/Thruster/EngineTable/Resistance/Maneuver/Appendage/Harbor*/Tug/TrafficShip ⏳
│
├── Services/
│   ├── Dialog/              # IInstructorDialogService (보조 다이얼로그 표시) ✅
│   └── Scenario/            # IScenarioLoader/ScenarioLoader (DB 시나리오 → 엔진 환경+교통선) ✅
│
├── Views/                   # XAML 화면 ✅ (MainWindow → ControlPanel 호스팅)
│   ├── MainWindow.xaml      # 합성 루트: Instructor + DialogService + ControlViewModel 주입
│   ├── Pages/               # SubMain1~4
│   ├── Panels/              # ControlPanel ✅(게이지+readout+지령슬라이더+버튼+리스트)
│   └── Dialogs/             # Wave/Wind/CurrentDialog + EnvironmentDialogService ✅
│
└── Controls/                # MFC OLE 커스텀 컨트롤 대체
    ├── GaugeMath.cs         # 게이지 각도/위치 계산(순수) ✅
    ├── AnalogGauge/         # CAGauge → 원형 다이얼+바늘 ✅
    ├── LinearGauge/         # CLGauge → 수평 바+포인터 ✅
    ├── Selector/            # CSelector → 다위치 선택(클릭 순환) ✅
    ├── Toggle/              # CToggle → 온/오프 스위치 ✅
    └── Knob/                # CKnob → 회전 노브(휠 입력) ✅
```

## 코딩 규칙

- **Models**: C++ 공유 계약과 바이너리 호환되는 **마샬링 구조체**.
  - `[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Ansi)]` + `public struct`.
  - 레이아웃 보장을 위해 **속성(property)이 아닌 public 필드(field)** 사용.
  - 관찰 가능성·바인딩은 ViewModel 계층에서 래핑한다(`INotifyPropertyChanged` 미사용).
- **ViewModels**: CommunityToolkit.Mvvm 의 `ObservableObject` 를 직접 상속한다.
  별도 `ViewModelBase` 를 만들지 않는다 (단일 래퍼 추상화 회피).
  - `[ObservableProperty]`, `[RelayCommand]` 소스 제너레이터를 사용한다.
- 원본 C++ 구조체/클래스와의 대응 관계는 XML 주석(`<c>원본명</c>`) 또는 인라인 `// 원본필드` 주석으로 남긴다.

### 모델 네이밍 규칙 (InstData 계열)

- 헝가리안 접두어(`m_`, `b`, `w`, `dw`, `n`, `d`, `sz`, `st`, `by`, `i`, `l`, `f`, `c`)만 제거하고 **나머지 이름은 그대로** 유지(약어 확장·개념 변경 금지).
- bool(`b` 접두어)은 `Is` 접두어를 붙인다. 예) `bGunShot` → `IsGunShot`, `m_bRunning` → `IsRunning`.
- `c` 접두어 bool(`cLightIntensity`)은 `c`만 제거하고 `Is`는 붙이지 않는다 → `LightIntensity`.
- 약어/언더스코어는 그대로: `RPM`, `GPS`, `MMSI`, `IMONo`, `DP_Auto_All`, `Joystick_x`.
- **이름 충돌 처리**(같은 struct에 동일 이름 매핑 시): 주(主) 필드는 clean 유지, 충돌난 보조 필드 끝에 헝가리안 타입 토큰을 대문자로 접미.
  - `m_szShipType`→`ShipTypeSZ`, `m_wShipType`→`ShipType`
  - `m_TimeStep`→`TimeStep`, `m_dwTimeStep`→`TimeStepDW`
  - `m_wEngineType`→`EngineType`, `m_dwEngineType`→`EngineTypeDW`
- **원본 특이사항**: `MmuInstData`의 원본 `typedef long m_timeStart;`(L1679)는 필드가 아닌 typedef 선언(원본 버그)이라 포팅에서 제외.

### 마샬링 규칙

- 패킹: `Pack = 8` (원본 IPC 헤더 `#pragma pack(8)` 및 MSVC 기본값 기준).
- C++ `BOOL`(4바이트) → `[MarshalAs(UnmanagedType.Bool)]`, C++ `bool`(1바이트) → `[MarshalAs(UnmanagedType.U1)]`.
  - 1바이트 bool은 `ShipGun.IsGunShot`, `LynxParking.IsParking`, `InstData.IsCheckDepthEdit`, `InstData.IsDepthInstructor` 뿐. 나머지는 모두 BOOL.
- 고정 배열 `T[N]` → `[MarshalAs(UnmanagedType.ByValArray, SizeConst = N)]`. BOOL 배열은 `ArraySubType = UnmanagedType.Bool`.
- 문자열 `char[N]`/`DBName(16)` → `[MarshalAs(UnmanagedType.ByValTStr, SizeConst = N)]` (CharSet.Ansi).
- 2D `char[A][B]` → `byte[A*B]` (예: `m_szBollardName[50][20]` → `byte[1000]`).
- 포인터 `T* m_pX` → `IntPtr` (실제 배열은 별도 마샬링; 바이너리 슬롯만 일치).
- ⚠️ TCHAR 필드는 MBCS(ANSI) 빌드를 가정(`CharSet.Ansi`). 원본이 UNICODE 빌드면 크기가 2배가 되므로 재확인 필요.
- 직렬화 변환은 `Services/Marshalling/StructConverter` (`ToBytes`/`FromBytes`) 사용. `Marshal.SizeOf` 전 구조체 검증 완료.

## 진행 단계

1. ✅ **1단계 — 골격 + 전체 데이터 모델**: 빌드 가능한 WPF 프로젝트 + InstData 계열 전체 포팅(마샬링 구조체) + `StructConverter`(IPC 직렬화)
2. 🔶 2단계 — 통신 서비스 레이어: UDP 전송 기반(`UdpChannel`) + BridgeIOS 서비스(레퍼런스) ✅ / 나머지 소켓(PCB·AIS·ECDIS·Flag·SearchLight·Wpts) ⏳
2.5 🔶 Core 엔진 — `Instructor`(원본 핵심 클래스): 생명주기 + 주기 루프 + 상태머신 + 이벤트 ✅ / `IMotionSolver` 추상화 + `MotionDataMapper`(Math2InstData→InstData 자선·엔진·환경) + 엔진 연결 ✅ / 실제 물리 클라이언트(TCP CArchive 핸드셰이크 + UDP) + Datum 지오 + 교통선 매핑 + Inst2MathData 송신본 구성 ⏳
3. 🔶 3단계 — 메인 컨트롤 패널 UI + ViewModel:
   - `ControlViewModel`(원본 `CControlDlg::ConsoleUpdate` 텔레메트리 표시 + Start/Pause/Stop 생명주기 커맨드, Ticked/StatusChanged 구독 + UI 스레드 마샬링) + `ControlPanel`(readout+버튼) + MainWindow 연결 ✅
   - 교통선/예인선 리스트(`TrafficListViewModel`/`TrafficListMapper`/`TrafficRow`/`TugRow`, 원본 `UpdateTrafficList`+`TugCommand` 이식: tugCount/ShipType 분류·선수방위 정규화·MaxForce/1000·명령 텍스트) ✅
   - 지령 입력(러더 ±45/엔진 ±1/선수·선미 스러스터 ±1) — `Core/OperatorCommand` + `IInstructor.SetCommand`(스레드 안전, `_gate` 락 + 틱 락) + ControlViewModel 입력 속성(단방향 UI→엔진) + ControlPanel 슬라이더. blank InstData 는 제로버퍼 역마샬링으로 배열 할당 ✅
   - 게이지 스트립 — HDG 컴퍼스/SPD/ROT 아날로그 + RPM PORT·STBD/RUDDER 리니어, 텔레메트리 바인딩 ✅
   - **교통선 라이브 공급원 배선** — `Instructor` 가 교통선 배열 보유(`SetTrafficShips`) + 스레드 안전 스냅샷(`GetTrafficSnapshot`/`TrafficSnapshot`), VM이 틱마다 스냅샷으로 리스트 갱신 ✅
   - **시나리오 로딩** — `Services/Scenario/ScenarioLoader`(DB `[Scenario]`→환경 setpoint `SetEnvironment`, `[ScenarioShips]`→교통선 `SetTrafficShips`(ShipType 분류)) + ControlPanel 시나리오 콤보/새로고침/불러오기(예외 가드). 자선 제원 적용·자동 시작은 이후 ✅
   - 나머지 서브 다이얼로그(앵커/등화/포/뷰/엔진/윈치 등)·소켓 연동·게이지 눈금 아트워크 ⏳
4. 🔶 4단계 — 보조 다이얼로그 (`Views/Dialogs` + `IInstructorDialogService` MVVM 경계, 모달리스 즉시반영):
   - 환경 Wave/Wind/Current/Depth — `EnvironmentCommand` + `IInstructor.SetEnvironment` + `EnvironmentViewModel` ✅
   - 고장/알람 — `Core/FaultState` + `IInstructor.SetFaults`/`GetFaults` + `AlarmViewModel`(열 때 Reload, 토글 시 전체 적용) ✅
   - 뷰포인트(`ViewCommand`+`SetView`+`ViewpointViewModel`) / 자선 특수효과(`OwnshipEffectsCommand`+`SetOwnshipEffects`+`OwnshipEffectsViewModel`) ✅
   - 앵커(`AnchorCommand`/`AnchorState` + `SetAnchor`/`GetAnchorState` + `AnchorViewModel`, 읽기-back) / 자선 포(`GunCommand` + `SetOwnshipGun` + `OwnshipGunViewModel` 4문) ✅
   - 자선 등화(`LightCommand`/`LightState` + `SetLight`/`GetLightState` + `LightViewModel`, 읽기-back; 항해등/신호등1·2, Sig2 5↔6 상호배타, All ON/OFF) ✅
   - 자선 엔진(`EngineCommand`/`EngineState`/`EngineConstants` + `SetEngine`/`GetEngineState` + `EngineViewModel`+`EngineSideViewModel`, 읽기-back; PORT/STBD 양현, 디젤↔터빈 클러치 상호배타+엔진선택, 클러치 CONNECT=0 반전인코딩, 쌍축/VSP/MHC/엔진종류별 가용성, Semi 모드 RPM·피치) ✅
   - 예인선 운용(`TugCommand` + `SetTug` + `TugViewModel`+`TugItemViewModel`; 교통선 스냅샷에서 예인선 추출·선택, 명령 Start/Quit/Push/Pull/Connect/Disconnect/Tow/Move·Alongside, TUGFLAG 상태머신 기반 가용성, 목표위치(초크 22)/CW·CCW/Tractor 추력범위, 방향·추력) ✅
   - 윈치/계류(`WinchCommand`/`WinchState` + `SetWinch`/`GetWinchState`/`SetBreakingLoad` + `WinchViewModel`+`WinchLineViewModel`, 읽기-back; 초크 22별 볼라드 연결/명령/장력, BollardPos는 엔진이 BollardId로 조회, 파단하중 설정/초기화 검증) ✅
   - 나머지(서치라이트/신호기…) ⏳
5. ✅ 5단계 — 커스텀 컨트롤: `GaugeMath`(순수) + `AnalogGauge`(CAGauge) + `LinearGauge`(CLGauge) + `Toggle`(CToggle, 온/오프) + `Selector`(CSelector, 다위치 순환) + `Knob`(CKnob, 휠 입력). 각도 계산은 `GaugeMath` 재사용.
6. 🔶 6단계 — DB Repository (원본 `Library/Database` 의 ODBC `CRecordset` 이식): ODBC DSN(`Simulator`/KNTS) 연결 추상화(`IDbConnectionFactory`) + `DatabaseOptions`(appsettings) + 엔티티/리포지토리(인터페이스+ODBC). `[OwnShip]`/`[Scenario]`/`[ScenarioShips]` + 자선구성 6종(`[Hull]`/`[Engine]`/`[Rudder]`/`[Anchor]`/`[Chock]`/`[UpperStruct]`) ✅ / 나머지(Propeller·Thruster·EngineTable·Resistance·Maneuver·Appendage·Harbor*·Tug·TrafficShip) ⏳. ⚠️ 실제 접속은 DSN 구성 필요(환경상 빌드/계약만 검증).
