namespace LocalSave
{
	public class SaveItem<T>
	{
		private T _value;

		private readonly SaveBehaviour _saveBehaviour;

		public T Value
		{
			get
			{
				return default(T);
			}
			set
			{
			}
		}

		public SaveItem()
		{
		}

		public SaveItem(T defaultValue, SaveBehaviour saveBehaviour)
		{
		}

		public static implicit operator T(SaveItem<T> p)
		{
			return default(T);
		}
	}
}
