using System.Runtime.InteropServices;
using System.Windows;

namespace StageManager.Services
{
	/// <summary>
	/// Which screen edge the sidebar docks to, and every number that follows from it.
	/// <para>
	/// The side is read once, when the process starts, and never changes while it runs.
	/// Several things are baked in at that point and cannot follow a live change: the XAML
	/// pulls its alignment, padding and hover origin from here through <c>x:Static</c>, and
	/// every tile caches a transform solved for one side. So the tray-menu toggle only
	/// stores the choice, and it takes effect on the next start.
	/// </para>
	/// <para>
	/// Everything here is written so that the left side reproduces the pre-existing
	/// behaviour exactly — left is the identity case, right is the mirror image.
	/// </para>
	/// </summary>
	public static class SidebarLayout
	{
		/// <summary>True when the sidebar is docked to the right edge of the primary monitor.</summary>
		public static readonly bool IsRight = Settings.GetSidebarOnRight();

		/// <summary>
		/// True when the cards are drawn flat instead of tilted in 3D. Unlike the side, this can
		/// change while the app runs: nothing is baked in, the tilt angles and card sizes are
		/// re-read from here whenever they are computed.
		/// </summary>
		public static bool Flat3D { get; set; } = Settings.GetDisable3DEffect();

		/// <summary>
		/// Multiplier for every card-edge angle. The tilt law and the DPs use "positive = right
		/// end rises"; a card on the right edge is the horizontal mirror image of one on the
		/// left, and mirroring a slope negates it.
		/// </summary>
		public static double TiltSign => IsRight ? -1.0 : 1.0;

		/// <summary>Side a tile pins its edge to — the edge facing the screen border.</summary>
		public static HorizontalAlignment TileAlignment => IsRight ? HorizontalAlignment.Right : HorizontalAlignment.Left;

		/// <summary>Where a hovered tile's scale is anchored: its screen-side edge, so it grows toward the stage.</summary>
		public static Point HoverOrigin => IsRight ? new Point(1.0, 0.5) : new Point(0.0, 0.5);

		/// <summary>Gap between the tiles and the screen border.</summary>
		public static Thickness ListPadding => IsRight ? new Thickness(0, 0, 22, 0) : new Thickness(22, 0, 0, 0);

		/// <summary>
		/// <see cref="Window.Left"/> (DIPs) of the sidebar when it is showing. The left side keeps
		/// the literal 0 it always had.
		/// </summary>
		public static double DockedLeft(double sidebarWidth)
			=> IsRight ? SystemParameters.WorkArea.Right - sidebarWidth : 0.0;

		/// <summary>
		/// <see cref="Window.Left"/> (DIPs) of the sidebar when it is parked off-screen. Parked,
		/// not hidden, so DWM keeps compositing the tiles.
		/// </summary>
		public static double ParkedLeft(double sidebarWidth)
			=> IsRight ? SystemParameters.WorkArea.Right : -sidebarWidth;

		/// <summary>
		/// Starting X offset for the slide-in of an overlay that travels with the sidebar, and
		/// the end offset of the slide-out. Negative moves it off the left edge, positive off
		/// the right.
		/// </summary>
		public static double SlideOffset(double sidebarWidth) => IsRight ? sidebarWidth : -sidebarWidth;

		/// <summary>
		/// Right edge of the primary monitor's work area in physical pixels — the same space
		/// as global mouse-hook coordinates and window rects. A call per mouse move is fine:
		/// this is one cheap user32 call.
		/// </summary>
		public static double WorkAreaRightPhysical()
		{
			return SystemParametersInfo(SPI_GETWORKAREA, 0, out var rect, 0)
				? rect.Right
				: GetSystemMetrics(SM_CXSCREEN);
		}

		/// <summary>Right edge of the primary monitor in physical pixels.</summary>
		public static double ScreenRightPhysical() => GetSystemMetrics(SM_CXSCREEN);

		private const int SM_CXSCREEN = 0;
		private const uint SPI_GETWORKAREA = 0x0030;

		[StructLayout(LayoutKind.Sequential)]
		private struct RECT
		{
			public int Left, Top, Right, Bottom;
		}

		[DllImport("user32.dll")]
		private static extern int GetSystemMetrics(int nIndex);

		[DllImport("user32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SystemParametersInfo(uint uiAction, uint uiParam, out RECT pvParam, uint fWinIni);
	}
}
