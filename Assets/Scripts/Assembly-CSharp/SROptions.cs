using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SRDebugger;
using Segmentation;
using UnityEngine;

public class SROptions : INotifyPropertyChanged
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field)]
	public sealed class DisplayNameAttribute : System.ComponentModel.DisplayNameAttribute
	{
		public DisplayNameAttribute(string displayName)
		{
		}
	}

	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public sealed class IncrementAttribute : SRDebugger.IncrementAttribute
	{
		public IncrementAttribute(double increment)
			: base(0.0)
		{
		}
	}

	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public sealed class NumberRangeAttribute : SRDebugger.NumberRangeAttribute
	{
		public NumberRangeAttribute(double min, double max)
			: base(0.0, 0.0)
		{
		}
	}

	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field)]
	public sealed class SortAttribute : SRDebugger.SortAttribute
	{
		public SortAttribute(int priority)
			: base(0)
		{
		}
	}

	private static readonly SROptions _current;

	[Sort(3)]
	[Category("General")]
	public string Campaign
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[Sort(4)]
	[Category("General")]
	public UserSegment Segment
	{
		get
		{
			return default(UserSegment);
		}
		set
		{
		}
	}

	[Sort(1)]
	[Category("Level")]
	public int LevelIndex
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[Sort(6)]
	[Category("Level")]
	public bool LoopActive
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Sort(7)]
	[Category("Level")]
	public string ForcedCollection
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[Category("Test")]
	[Sort(1)]
	public int StreakCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[Category("Inventory")]
	public int Coin
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[Category("Inventory")]
	public int PrelevelRocket
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static SROptions Current => null;

	public event SROptionsPropertyChanged PropertyChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private event PropertyChangedEventHandler InterfacePropertyChangedEventHandler
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
	{
		add
		{
		}
		remove
		{
		}
	}

	[Category("General")]
	[Sort(1)]
	public void RemoveAllData()
	{
	}

	public static void ClearPersistentData()
	{
	}

	[Category("General")]
	[Sort(2)]
	public void OpenMediationDebugger()
	{
	}

	[Category("Level")]
	[Sort(2)]
	public void LoadLevel()
	{
	}

	[Sort(3)]
	[Category("Level")]
	public void WinStage()
	{
	}

	[Category("Level")]
	[Sort(3)]
	public void Fail()
	{
	}

	[Sort(5)]
	[Category("Level")]
	public void LoadMenu()
	{
	}

	[Category("Level")]
	[Sort(8)]
	public void DownloadCollection()
	{
	}

	[Category("Inventory")]
	public void RemoveLife()
	{
	}

	[Category("Inventory")]
	public void FullLife()
	{
	}

	[Category("Inventory")]
	public void Add30mUnlimitedLife()
	{
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	public static void OnStartup()
	{
	}

	public void OnPropertyChanged(string propertyName)
	{
	}
}
