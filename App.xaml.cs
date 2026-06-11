using System;
using System.Windows;
using InstructConsole.Repository.Db;
using InstructConsole.Services.Network;
using Microsoft.Extensions.Configuration;

namespace InstructConsole;

/// <summary>
/// 애플리케이션 진입점. appsettings.json 에서 설정을 로드한다.
/// (DI 컨테이너 구성은 이후 단계에서 확장 예정)
/// </summary>
public partial class App : Application
{
    /// <summary>로드된 네트워크 설정.</summary>
    public NetworkOptions Network { get; private set; } = new();

    /// <summary>로드된 DB 설정.</summary>
    public DatabaseOptions Database { get; private set; } = new();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        Network = configuration.GetSection(NetworkOptions.SectionName).Get<NetworkOptions>() ?? new NetworkOptions();
        Database = configuration.GetSection(DatabaseOptions.SectionName).Get<DatabaseOptions>() ?? new DatabaseOptions();
    }
}
