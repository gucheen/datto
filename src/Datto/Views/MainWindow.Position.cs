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
 [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);
 [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr window, out NativeRect rect);
 bool placing;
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
  if (placing) return;
  placing = true;
  try {
   var anchor = panelAnchor;
   var area = Forms.Screen.FromPoint(new System.Drawing.Point(anchor.X, anchor.Y)).WorkingArea;
   var hwnd = new WindowInteropHelper(this).EnsureHandle();
   // Move first so WPF receives the destination monitor's DPI. WPF alone owns sizing;
   // mixing monitor pixels with WPF logical dimensions can clip the client surface.
   SetWindowPos(hwnd, IntPtr.Zero, anchor.X, anchor.Y, 0, 0, 0x0015);
   var dpi = System.Windows.Media.VisualTreeHelper.GetDpi(this);
   int inset = 2;
   Width = Math.Min(420, Math.Max(1, area.Width - inset * 2) / dpi.DpiScaleX);
   Height = Math.Min(66 + Math.Max(1, Math.Min(10, History.Items.Count)) * 38 + (string.IsNullOrEmpty(Status.Text) ? 0 : 24), Math.Max(1, area.Height - inset * 2) / dpi.DpiScaleY);
   UpdateLayout();
   if (!GetWindowRect(hwnd, out var bounds)) return;
   int width = bounds.Right - bounds.Left, height = bounds.Bottom - bounds.Top;
   int gap = (int)Math.Ceiling(8 * dpi.DpiScaleY);
   int x = Math.Clamp(anchor.X, area.Left + inset, Math.Max(area.Left + inset, area.Right - inset - width));
   int y = anchor.Y + gap;
   if (y + height > area.Bottom - inset) y = panelAnchorTop - gap - height;
   y = Math.Clamp(y, area.Top + inset, Math.Max(area.Top + inset, area.Bottom - inset - height));
   SetWindowPos(hwnd, IntPtr.Zero, x, y, 0, 0, 0x0015);
  } finally { placing = false; }
 }
}
