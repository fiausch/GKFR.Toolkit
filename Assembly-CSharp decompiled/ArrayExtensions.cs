using System;

public static class ArrayExtensions
{
	public static bool Contains<T>(this T[] a_array, T a_value)
	{
		int i;
		for (i = 0; i < a_array.Length && !object.Equals(a_array[i], a_value); i++)
		{
		}
		return i < a_array.Length;
	}

	public static void Populate<T>(this T[] a_array, T a_value)
	{
		for (int i = 0; i < a_array.Length; i++)
		{
			a_array[i] = a_value;
		}
	}

	public static void SortQuick<T>(this T[] arr, Func<T, T, int> comparer)
	{
		if (arr.Length > 1)
		{
			arr.SortQuick(0, arr.Length - 1, comparer);
		}
	}

	public static void SortQuick<T>(this T[] arr, int left, int right, Func<T, T, int> comparer)
	{
		int i = left;
		int num = right;
		T arg = arr[left];
		while (i <= num)
		{
			for (; comparer(arr[i], arg) < 0; i++)
			{
			}
			while (comparer(arr[num], arg) > 0)
			{
				num--;
			}
			if (i <= num)
			{
				T val = arr[i];
				arr[i] = arr[num];
				arr[num] = val;
				i++;
				num--;
			}
		}
		if (left < num)
		{
			arr.SortQuick(left, num, comparer);
		}
		if (i < right)
		{
			arr.SortQuick(i, right, comparer);
		}
	}
}
