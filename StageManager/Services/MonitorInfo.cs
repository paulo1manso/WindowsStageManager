using StageManager.Native.PInvoke;
using StageManager.Strategies;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StageManager.Services
{
	/// <summary>
	/// One monitor: its device name and its rects in physical pixels, the same space as window
	/// rects, <c>SetWindowPos</c> and global mouse-hook coordinates.
	/// </summary>
	public sealed class MonitorInfo
	{
		public string DeviceName { get; }

		/// <summary>The whole monitor.</summary>
		public Rectangle Bounds { get; }

		/// <summary>The monitor minus the taskbar and other docked bars.</summary>
		public Rectangle WorkArea { get; }

		public bool IsPrimary { get; }

		private MonitorInfo(Screen screen)
		{
			DeviceName = screen.DeviceName;
			Bounds = screen.Bounds;
			WorkArea = screen.WorkingArea;
			IsPrimary = screen.Primary;
		}

		public static MonitorInfo Primary()
			=> new MonitorInfo(Screen.PrimaryScreen ?? Screen.AllScreens[0]);

		public static IReadOnlyList<MonitorInfo> All()
			=> Screen.AllScreens.Select(s => new MonitorInfo(s)).ToArray();

		/// <summary>
		/// Device name of the monitor a window belongs to, or null when that cannot be told (a
		/// minimized window has no usable rect). A parked window is read from the rect it had
		/// on stage, not from where it is parked: past the corner of the desktop, which maps
		/// to whichever monitor happens to be nearest.
		/// </summary>
		public static string? NameOfWindow(IntPtr handle)
		{
			try
			{
				Rectangle? rect = null;

				if (OpacityWindowStrategy.TryGetStageRect(handle, out var x, out var y, out var w, out var h))
				{
					rect = new Rectangle(x, y, w, h);
				}
				else if (!Win32.IsIconic(handle))
				{
					var r = new Win32.Rect();
					if (Win32.GetWindowRect(handle, ref r))
						rect = new Rectangle(r.Left, r.Top, Math.Max(1, r.Width), Math.Max(1, r.Height));
				}

				return rect is Rectangle found ? Screen.FromRectangle(found).DeviceName : null;
			}
			catch
			{
				return null;
			}
		}

		/// <summary>True when the physical-pixel point is on this monitor.</summary>
		public bool Contains(int x, int y) => Bounds.Contains(x, y);
	}
}
