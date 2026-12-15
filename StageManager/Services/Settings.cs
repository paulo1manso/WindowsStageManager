using Microsoft.Win32;

namespace StageManager.Services
{
	public static class Settings
	{
		private const string REG_KEY = @"SOFTWARE\StageManager\Settings";

		public static void SetHideDesktopIcons(bool hideIcons)
		{
			using var key = Registry.CurrentUser.CreateSubKey(REG_KEY);
			key?.SetValue("HideDesktopIcons", hideIcons ? 1 : 0, RegistryValueKind.DWord);
		}

		public static bool GetHideDesktopIcons()
		{
			using var key = Registry.CurrentUser.OpenSubKey(REG_KEY);
			var raw = key?.GetValue("HideDesktopIcons");
			if (raw is int i) return i != 0;
			// Legacy: old versions stored bool as REG_SZ — reader always fell through to default true.
			// Treat legacy strings the same way so existing users keep their expected behavior.
			return true;
		}

		/// <summary>
		/// Whether the sidebar docks to the right screen edge instead of the left. Read once at
		/// startup (see <see cref="SidebarLayout"/>); a change applies on the next launch.
		/// </summary>
		public static void SetSidebarOnRight(bool onRight)
		{
			using var key = Registry.CurrentUser.CreateSubKey(REG_KEY);
			key?.SetValue("SidebarOnRight", onRight ? 1 : 0, RegistryValueKind.DWord);
		}

		public static bool GetSidebarOnRight()
		{
			using var key = Registry.CurrentUser.OpenSubKey(REG_KEY);
			return key?.GetValue("SidebarOnRight") is int i && i != 0;
		}

		/// <summary>Index into SidebarLayout.CardSizeFactors (0 = smallest).</summary>
		public static void SetCardSizeStep(int step)
		{
			using var key = Registry.CurrentUser.CreateSubKey(REG_KEY);
			key?.SetValue("CardSizeStep", step, RegistryValueKind.DWord);
		}

		public static int GetCardSizeStep()
		{
			using var key = Registry.CurrentUser.OpenSubKey(REG_KEY);
			return key?.GetValue("CardSizeStep") is int i ? i : 1;
		}

		/// <summary>Vertical position of the miniature list: 0 = top, 1 = center, 2 = bottom.</summary>
		public static void SetListAlignment(int alignment)
		{
			using var key = Registry.CurrentUser.CreateSubKey(REG_KEY);
			key?.SetValue("ListAlignment", alignment, RegistryValueKind.DWord);
		}

		public static int GetListAlignment()
		{
			using var key = Registry.CurrentUser.OpenSubKey(REG_KEY);
			return key?.GetValue("ListAlignment") is int i ? i : 1;
		}

		/// <summary>Rounded, contrast-coloured backing behind app icons. On unless switched off.</summary>
		public static void SetIconBackgrounds(bool on)
		{
			using var key = Registry.CurrentUser.CreateSubKey(REG_KEY);
			key?.SetValue("IconBackgrounds", on ? 1 : 0, RegistryValueKind.DWord);
		}

		public static bool GetIconBackgrounds()
		{
			using var key = Registry.CurrentUser.OpenSubKey(REG_KEY);
			return key?.GetValue("IconBackgrounds") is not int i || i != 0;
		}

		/// <summary>
		/// With several monitors, switching scene on one monitor leaves the other monitors' windows
		/// alone. On unless switched off.
		/// </summary>
		public static void SetMonitorAwareSwitching(bool on)
		{
			using var key = Registry.CurrentUser.CreateSubKey(REG_KEY);
			key?.SetValue("MonitorAwareSwitching", on ? 1 : 0, RegistryValueKind.DWord);
		}

		public static bool GetMonitorAwareSwitching()
		{
			using var key = Registry.CurrentUser.OpenSubKey(REG_KEY);
			return key?.GetValue("MonitorAwareSwitching") is not int i || i != 0;
		}

		/// <summary>One sidebar per monitor, each with the windows of its own monitor. On unless switched off.</summary>
		public static void SetSidebarPerMonitor(bool on)
		{
			using var key = Registry.CurrentUser.CreateSubKey(REG_KEY);
			key?.SetValue("SidebarPerMonitor", on ? 1 : 0, RegistryValueKind.DWord);
		}

		public static bool GetSidebarPerMonitor()
		{
			using var key = Registry.CurrentUser.OpenSubKey(REG_KEY);
			return key?.GetValue("SidebarPerMonitor") is not int i || i != 0;
		}

		/// <summary>Turns the 3D tilt of the sidebar cards off, leaving them flat.</summary>
		public static void SetDisable3DEffect(bool disabled)
		{
			using var key = Registry.CurrentUser.CreateSubKey(REG_KEY);
			key?.SetValue("Disable3DEffect", disabled ? 1 : 0, RegistryValueKind.DWord);
		}

		public static bool GetDisable3DEffect()
		{
			using var key = Registry.CurrentUser.OpenSubKey(REG_KEY);
			return key?.GetValue("Disable3DEffect") is int i && i != 0;
		}
	}
}