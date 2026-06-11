using System.Windows;
using InstructConsole.Repository.Db;
using InstructConsole.Repository.Scenario;
using InstructConsole.Services.Core;
using InstructConsole.Services.Scenario;
using InstructConsole.ViewModels.Control;
using InstructConsole.Views.Dialogs;

namespace InstructConsole.Views;

public partial class MainWindow : Window
{
    private readonly Instructor _instructor;

    public MainWindow()
    {
        InitializeComponent();

        // 구성 루트: 엔진 + 다이얼로그 서비스 + 시나리오 로더 + 컨트롤 ViewModel 구성 (DI 컨테이너 주입은 이후 단계)
        // MotionSolver(물리 브리지)는 아직 미주입 상태이며 엔진만 단독으로 진행한다.
        _instructor = new Instructor();
        var dialogService = new InstructorDialogService(this);

        // DB 시나리오 로더 (실제 접속은 DSN 구성 필요; 연결 실패 시 ViewModel에서 null 처리)
        DatabaseOptions database = ((App)Application.Current).Database;
        var connectionFactory = new OdbcConnectionFactory(database);
        var scenarioRepository = new ScenarioRepository(connectionFactory);
        var scenarioLoader = new ScenarioLoader(scenarioRepository, _instructor);

        ControlPanelView.DataContext = new ControlViewModel(_instructor, dialogService, scenarioLoader);

        Closed += (_, _) => _instructor.Dispose();
    }
}
