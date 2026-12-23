using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Util
{
	public static class DownloadHelper
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CDownloadTextAsync_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

			public string url;

			public TimeSpan? timeout;

			private CancellationTokenSource _003Ccts_003E5__2;

			private HttpResponseMessage _003Cresponse_003E5__3;

			private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__2;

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
		private struct _003CDownloadToFileAsync_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public string url;

			public string outputPath;

			public TimeSpan? timeout;

			private string _003CtmpPath_003E5__2;

			private CancellationTokenSource _003Ccts_003E5__3;

			private HttpResponseMessage _003Cresponse_003E5__4;

			private Stream _003CnetworkStream_003E5__5;

			private FileStream _003CfileStream_003E5__6;

			private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter _003C_003Eu__2;

			private object _003C_003E7__wrap6;

			private int _003C_003E7__wrap7;

			private object _003C_003E7__wrap8;

			private int _003C_003E7__wrap9;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__3;

			private ValueTaskAwaiter _003C_003Eu__4;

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

		private static readonly HttpClient Client;

		private static readonly TimeSpan DefaultTimeout;

		[AsyncStateMachine(typeof(_003CDownloadToFileAsync_003Ed__2))]
		public static Task DownloadToFileAsync(string url, string outputPath, TimeSpan? timeout = null)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CDownloadTextAsync_003Ed__3))]
		public static Task<string> DownloadTextAsync(string url, TimeSpan? timeout = null)
		{
			return null;
		}

		public static void DownloadText(string url, Action<string> onSuccess, Action<Exception> onError = null, TimeSpan? timeout = null)
		{
		}
	}
}
