#pragma once

extern "C"
{
    __declspec(dllexport) void Open();
    __declspec(dllexport) void Close();
    __declspec(dllexport) void Clear();

    __declspec(dllexport) void Log(
        const wchar_t* message,
        int level
    );
}