Imports System.Runtime.InteropServices

Module WindowsAPI

    Public Const WM_HOTKEY As Integer = &H312

    Public Const MOD_ALT As UInteger = &H1
    Public Const MOD_CONTROL As UInteger = &H2
    Public Const MOD_NOREPEAT As UInteger = &H4000

    Public Const HOTKEY_START As Integer = 1
    Public Const HOTKEY_RESET As Integer = 2

    <DllImport("user32.dll", SetLastError:=True)>
    Public Function RegisterHotKey(
        hWnd As IntPtr,
        id As Integer,
        fsModifiers As UInteger,
        vk As UInteger
    ) As Boolean
    End Function

    <DllImport("user32.dll", SetLastError:=True)>
    Public Function UnregisterHotKey(
        hWnd As IntPtr,
        id As Integer
    ) As Boolean
    End Function

End Module