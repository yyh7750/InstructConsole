namespace InstructConsole.Models.SignalFlag;

/// <summary>
/// 신호기 종류. (원본 <c>_FLAG</c> enum + 이미지 인덱스 대응)
/// 값은 시각화 엔진으로 전달되는 아이콘 인덱스(0~68)와 동일하다.
/// </summary>
public enum FlagType : short
{
    None  = -1,
    Blank = 0,

    // 문자기 (1~26)
    Alpha    = 1,
    Bravo    = 2,
    Charlie  = 3,
    Delta    = 4,
    Echo     = 5,
    Foxtrot  = 6,
    Golf     = 7,
    Hotel    = 8,
    India    = 9,
    Juliet   = 10,
    Kilo     = 11,
    Lima     = 12,
    Mike     = 13,
    November = 14,
    Oscar    = 15,
    Papa     = 16,
    Quebec   = 17,
    Romeo    = 18,
    Sierra   = 19,
    Tango    = 20,
    Uniform  = 21,
    Victory  = 22,
    Whiskey  = 23,
    Xray     = 24,
    Yankee   = 25,
    Zulu     = 26,

    // 숫자기 — 페넌트(27~36)
    PennantOne   = 27,
    PennantTwo   = 28,
    PennantThree = 29,
    PennantFour  = 30,
    PennantFive  = 31,
    PennantSix   = 32,
    PennantSeven = 33,
    PennantEight = 34,
    PennantNine  = 35,
    PennantZero  = 36,

    // 숫자기 — 사각형(37~46)
    NumOne   = 37,
    NumTwo   = 38,
    NumThree = 39,
    NumFour  = 40,
    NumFive  = 41,
    NumSix   = 42,
    NumSeven = 43,
    NumEight = 44,
    NumNine  = 45,
    NumZero  = 46,

    // 특수기 및 표기기(47~68)
    Answer       = 47,
    Screen       = 48,
    Designation  = 49,
    Emergency    = 50,
    Formation    = 51,
    Negative     = 52,
    PortFlag     = 53,
    Squadron     = 54,
    Subdivision  = 55,
    Turn         = 56,
    Corpen       = 57,
    Division     = 58,
    Flotilla     = 59,
    Interrogation = 60,
    Preparative  = 61,
    Speed        = 62,
    StarboardFlag = 63,
    Station      = 64,
    Sub01        = 65,
    Sub02        = 66,
    Sub03        = 67,
    Sub04        = 68,
}
