using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Util
{
	public static class ZipInstallHelper
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CExtractZipToDirectoryAsync_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public string targetDir;

			public string zipPath;

			public CancellationToken ct;

			private FileStream _003Cfs_003E5__2;

			private ZipArchive _003Carchive_003E5__3;

			private string _003CrootFullPath_003E5__4;

			private object _003C_003E7__wrap4;

			private int _003C_003E7__wrap5;

			private IEnumerator<ZipArchiveEntry> _003C_003E7__wrap6;

			private Stream _003CentryStream_003E5__8;

			private FileStream _003CoutStream_003E5__9;

			private object _003C_003E7__wrap9;

			private int _003C_003E7__wrap10;

			private object _003C_003E7__wrap11;

			private int _003C_003E7__wrap12;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ValueTaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CInstallAsync_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public string extractedDir;

			public string zipUrl;

			public TimeSpan? timeout;

			public CancellationToken ct;

			private string _003CzipPath_003E5__2;

			private string _003CtmpExtractDir_003E5__3;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CRunInstallGuardedAsync_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public string zipUrl;

			public string extractedDir;

			public TimeSpan? timeout;

			public CancellationToken ct;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static readonly object InFlightLock;

		private static readonly Dictionary<string, Task> InFlightByCollection;

		public static Task DownloadAndInstallZipAsync(string zipUrl, string extractedDir, TimeSpan? timeout = null, CancellationToken ct = default(CancellationToken))
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CRunInstallGuardedAsync_003Ed__3))]
		private static Task RunInstallGuardedAsync(string zipUrl, string extractedDir, TimeSpan? timeout, CancellationToken ct)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CInstallAsync_003Ed__4))]
		private static Task InstallAsync(string zipUrl, string extractedDir, TimeSpan? timeout, CancellationToken ct)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CExtractZipToDirectoryAsync_003Ed__5))]
		private static Task ExtractZipToDirectoryAsync(string zipPath, string targetDir, CancellationToken ct)
		{
			return null;
		}
	}
}
