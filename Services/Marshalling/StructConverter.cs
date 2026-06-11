using System;
using System.Runtime.InteropServices;

namespace InstructConsole.Services.Marshalling;

/// <summary>
/// 마샬링 가능한 구조체 ↔ 바이트 버퍼 변환. 소켓·메모리맵(IPC) 경계에서 사용한다.
/// 모델 구조체는 모두 <c>[StructLayout(Sequential, Pack=8, CharSet=Ansi)]</c> 로
/// C++ 공유 계약(InstData 등)과 바이너리 호환된다.
/// </summary>
/// <remarks>
/// <see cref="ToBytes{T}"/> 사용 시 구조체의 고정 배열 필드(ByValArray)는
/// 반드시 SizeConst 크기로 초기화되어 있어야 한다(null이면 마샬러가 예외).
/// 수신(<see cref="FromBytes{T}"/>)은 마샬러가 배열을 할당하므로 별도 초기화가 필요 없다.
/// </remarks>
public static class StructConverter
{
    /// <summary>구조체의 마샬링 크기(바이트).</summary>
    public static int SizeOf<T>() where T : struct => Marshal.SizeOf<T>();

    /// <summary>구조체를 바이트 배열로 직렬화한다.</summary>
    public static byte[] ToBytes<T>(in T value) where T : struct
    {
        int size = Marshal.SizeOf<T>();
        var buffer = new byte[size];
        nint ptr = Marshal.AllocHGlobal(size);
        try
        {
            Marshal.StructureToPtr(value, ptr, fDeleteOld: false);
            Marshal.Copy(ptr, buffer, 0, size);
        }
        finally
        {
            Marshal.FreeHGlobal(ptr);
        }
        return buffer;
    }

    /// <summary>바이트 배열을 구조체로 역직렬화한다.</summary>
    public static T FromBytes<T>(byte[] buffer, int offset = 0) where T : struct
    {
        int size = Marshal.SizeOf<T>();
        if (offset < 0 || buffer.Length - offset < size)
        {
            throw new ArgumentException(
                $"버퍼 크기 부족: 사용 가능 {buffer.Length - offset}바이트 < 필요 {size}바이트 ({typeof(T).Name})");
        }

        nint ptr = Marshal.AllocHGlobal(size);
        try
        {
            Marshal.Copy(buffer, offset, ptr, size);
            return Marshal.PtrToStructure<T>(ptr);
        }
        finally
        {
            Marshal.FreeHGlobal(ptr);
        }
    }
}
