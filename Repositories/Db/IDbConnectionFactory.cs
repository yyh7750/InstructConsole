using System.Data.Odbc;

namespace InstructConsole.Repository.Db;

/// <summary>
/// ODBC 연결 생성기. 연결 문자열을 한곳에 모으고, 리포지토리가 접속 수명을 직접 관리하지 않도록 분리한다.
/// (외부 DB 의존 → 인터페이스로 추상화하여 테스트에서 대체 가능)
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>닫힌 상태의 새 ODBC 연결을 만든다(호출자가 Open/Dispose).</summary>
    OdbcConnection Create();
}
