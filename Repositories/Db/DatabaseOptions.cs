namespace InstructConsole.Repository.Db;

/// <summary>
/// 시뮬레이터 DB 접속 설정. (원본 <c>Library/Database/define.hpp</c> 의 <c>SIM_ODBC</c> 대응)
/// appsettings.json 의 "Database" 섹션에서 로드.
/// </summary>
public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    /// <summary>ODBC 연결 문자열. 기본값은 원본 DSN(Simulator/KNTS).</summary>
    public string ConnectionString { get; set; } = "DSN=Simulator;UID=KNTS;PWD=KNTS";
}
