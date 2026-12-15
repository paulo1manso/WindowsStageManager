using SharpHook;
using System;
using System.Threading.Tasks;

namespace StageManager.Services
{
	/// <summary>
	/// One global mouse hook for the whole process. The native hook underneath SharpHook is a
	/// singleton, and with a sidebar per monitor there are several windows that want its events,
	/// so they subscribe here instead of each starting their own.
	/// </summary>
	internal static class SharedMouseHook
	{
		private static readonly object Gate = new();
		private static TaskPoolGlobalHook? _hook;
		private static int _users;

		public static event EventHandler<MouseHookEventArgs>? MousePressed;
		public static event EventHandler<MouseHookEventArgs>? MouseReleased;
		public static event EventHandler<MouseHookEventArgs>? MouseMoved;

		/// <summary>Starts the hook for the first user; later users share it.</summary>
		public static void Acquire()
		{
			lock (Gate)
			{
				if (_users++ > 0)
					return;

				var hook = new TaskPoolGlobalHook();
				hook.MousePressed += (s, e) => MousePressed?.Invoke(s, e);
				hook.MouseReleased += (s, e) => MouseReleased?.Invoke(s, e);
				hook.MouseMoved += (s, e) => MouseMoved?.Invoke(s, e);
				_hook = hook;

				Task.Run(hook.Run);
			}
		}

		/// <summary>Stops the hook when the last user lets go of it.</summary>
		public static void Release()
		{
			lock (Gate)
			{
				if (_users == 0 || --_users > 0)
					return;

				var hook = _hook;
				_hook = null;

				try
				{
					hook?.Dispose();
				}
				catch (HookException)
				{
				}
			}
		}
	}
}
