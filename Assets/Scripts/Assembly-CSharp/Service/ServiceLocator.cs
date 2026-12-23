using System;
using System.Collections.Generic;
using UnityEngine;

namespace Service
{
	public static class ServiceLocator
	{
		private static readonly Dictionary<Type, object> _services = new Dictionary<Type, object>();

		public static void Register<T>(T service)
		{
			if (service == null)
			{
				return;
			}
			_services[typeof(T)] = service;
		}

		public static void Register<T>(Type type, T service)
		{
			if (type == null || service == null)
			{
				return;
			}
			_services[type] = service;
		}

		public static T Get<T>()
		{
			if (_services.TryGetValue(typeof(T), out var service) && service is T typed)
			{
				return typed;
			}
			return default;
		}

		public static void Unregister<T>(Type type, T service)
		{
			Type key = type ?? typeof(T);
			if (_services.TryGetValue(key, out var existing) && ReferenceEquals(existing, service))
			{
				_services.Remove(key);
			}
		}
	}
}
