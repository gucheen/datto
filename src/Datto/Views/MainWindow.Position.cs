using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using Forms = System.Windows.Forms;
namespace Datto;
public partial class MainWindow {
 [StructLayout(LayoutKind.Sequential)] struct NativePoint { public int X, Y; }
 [StructLayout(LayoutKind.Sequential)] struct NativeRect { public int Left, Top, Right, Bottom; }
 [StructLayout(LayoutKind.Sequential)] struct GuiThreadInfo {
  public int Size; public uint Flags;
  public IntPtr Active, Focus, Capture, MenuOwner, MoveSize, Caret;
  public NativeRect CaretRect;
 }
 [DllImport("user32.dll")] static extern bool GetGUIThreadInfo(uint thread, ref GuiThreadInfo info);
 [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr window, ref NativePoint point);
 [DllImport("user32.dll")] static extern bool GetCursorPos(out NativePoint point);
 [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(NativePoint point, uint flags);
 [DllImport("shcore.dll")] static extern int GetDpiForMonitor(IntPtr monitor, int type, out uint x, out uint y);
 [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);
 bool positioned;
 NativePoint panelAnchor; int panelAnchorTop;
 void ResizePanel() { if (positioned) PlacePanel(); }
 void PositionPanel() {
  GetCursorPos(out var anchor);
  int anchorTop = anchor.Y;
  var foreground = GetForegroundWindow();
  var thread = GetWindowThreadProcessId(foreground, out uint pid);
  var info = new GuiThreadInfo { Size = Marshal.SizeOf<GuiThreadInfo>() };
  if (pid != (uint)Environment.ProcessId && thread != 0 && GetGUIThreadInfo(thread, ref info) && info.Caret != IntPtr.Zero) {
   var bottom = new NativePoint { X = info.CaretRect.Left, Y = info.CaretRect.Bottom };
   var top = new NativePoint { X = info.CaretRect.Left, Y = info.CaretRect.Top };
   if (ClientToScreen(info.Caret, ref bottom) && ClientToScreen(info.Caret, ref top)) { anchor = bottom; anchorTop = top.Y; }
  }
  panelAnchor = anchor; panelAnchorTop = anchorTop; positioned = true;
  PlacePanel();
 }
 void PlacePanel() {
  var anchor = panelAnchor; int anchorTop = panelAnchorTop;
  var area = Forms.Screen.FromPoint(new System.Drawing.Point(anchor.X, anchor.Y)).WorkingArea;
  double scale = GetDpiForMonitor(MonitorFromPoint(anchor, 2), 0, out uint dpi, out _) == 0 ? dpi / 96.0 : 1;
  Width = Math.Min(420, area.Width / scale); Height = Math.Min(64 + Math.Max(1, Math.Min(10, History.Items.Count)) * 38 + (string.IsNullOrEmpty(Status.Text) ? 0 : 24), area.Height / scale);
  int width = (int)Math.Round(Width * scale), height = (int)Math.Round(Height * scale);
  int gap = (int)Math.Round(8 * scale);
  int x = Math.Clamp(anchor.X, area.Left, area.Right - width);
  int y = anchor.Y + gap;
  if (y + height > area.Bottom) y = anchorTop - gap - height;
  y = Math.Clamp(y, area.Top, area.Bottom - height);
  var hwnd = new WindowInteropHelper(this).EnsureHandle();
  SetWindowPos(hwnd, IntPtr.Zero, x, y, width, height, 0x0014);
  positioned = true;
 }
}
