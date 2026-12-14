#include "Debug.h"
#include <Windows.h>
#include <iostream>
#include <string>
#include <mutex>

static HANDLE output = nullptr;
static bool ownsConsole = false;
static std::mutex lock;

void Open()
{
    std::lock_guard<std::mutex> guard(lock);

    if (output != nullptr)
        return;

    ownsConsole = AllocConsole() != FALSE;

    output = GetStdHandle(STD_OUTPUT_HANDLE);

    if (output == INVALID_HANDLE_VALUE)
    {
        output = nullptr;
        return;
    }

    if (ownsConsole)
        SetConsoleTitleW(L"ComponStat | Debug Console");
}

void Log(const wchar_t* message, int level)
{
    std::lock_guard<std::mutex> guard(lock);

    if (!output || !message)
        return;

    SYSTEMTIME time;
    GetLocalTime(&time);

    wchar_t timestamp[32];

    swprintf_s(
        timestamp,
        L"[%02d:%02d:%02d] ",
        time.wHour,
        time.wMinute,
        time.wSecond
    );

    const wchar_t* prefix;
    WORD color;

    switch (level)
    {
    case 1:
        prefix = L"[SUCCESS] ";
        color = 10;
        break;

    case 2:
        prefix = L"[WARNING] ";
        color = 14;
        break;

    case 3:
        prefix = L"[ERROR]   ";
        color = 12;
        break;

    case 4:
        prefix = L"[DEBUG]   ";
        color = 11;
        break;

    default:
        prefix = L"[INFO]    ";
        color = 7;
        break;
    }

    DWORD written;

    SetConsoleTextAttribute(output, 8);

    WriteConsoleW(
        output, timestamp,
        (DWORD)wcslen(timestamp),
        &written, nullptr
    );

    SetConsoleTextAttribute(output, color);

    WriteConsoleW(
        output, prefix,
        (DWORD)wcslen(prefix),
        &written, nullptr
    );

    SetConsoleTextAttribute(output, 7);

    std::wstring text = std::wstring(message) + L"\r\n";

    WriteConsoleW(
        output, text.c_str(),
        (DWORD)text.length(),
        &written, nullptr
    );
}

void Clear()
{
    std::lock_guard<std::mutex> guard(lock);

    if (!output)
        return;

    CONSOLE_SCREEN_BUFFER_INFO info;

    if (!GetConsoleScreenBufferInfo(output, &info))
        return;

    DWORD size = info.dwSize.X * info.dwSize.Y;
    DWORD written;
    COORD origin = { 0, 0 };

    FillConsoleOutputCharacterW(
        output, L' ', size, origin, &written
    );

    FillConsoleOutputAttribute(
        output, 7, size, origin, &written
    );

    SetConsoleCursorPosition(output, origin);
}

void Close()
{
    std::lock_guard<std::mutex> guard(lock);

    if (ownsConsole)
        FreeConsole();

    output = nullptr;
    ownsConsole = false;
}