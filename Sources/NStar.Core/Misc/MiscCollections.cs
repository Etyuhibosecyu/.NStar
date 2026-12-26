namespace NStar.Core;

[ComVisible(true), DebuggerDisplay("Length = {Length}"), Serializable]
public readonly record struct Chain(int Start, int Length) : IReadOnlyList<int>
{
	public Chain(int length) : this(0, length) { }

	public int this[int index]
	{
		get
		{
			if (index < 0 || index >= Length)
				throw new IndexOutOfRangeException();
			return Start + index;
		}
	}

	public int Length { get; } = Max(Length, 0);

	public readonly Enumerator GetEnumerator() => new(this);

	IEnumerator<int> IEnumerable<int>.GetEnumerator() => GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

	public readonly int[] ToArray()
	{
		var start = Start;
		var array = GC.AllocateUninitializedArray<int>(Length);
		if (Length >= 256)
			Parallel.For(0, Length, i => array[i] = start + i);
		else
			for (var i = 0; i < Length; i++)
				array[i] = start + i;
		return array;
	}

	public readonly List<int> ToList()
	{
		var start = Start;
		var list = RedStarSoftLinq.EmptyList<int>(Length);
		if (Length >= 256)
			Parallel.For(0, Length, i => list[i] = start + i);
		else
			for (var i = 0; i < Length; i++)
				list[i] = start + i;
		return list;
	}

	public struct Enumerator(Chain chain) : IEnumerator<int>
	{
		private readonly Chain chain = chain;
		private int index = 0;

		public int Current { get; private set; } = chain.Start;

		readonly object IEnumerator.Current => Current;

		public void Dispose() => index = chain.Length;

		public bool MoveNext()
		{
			if (index < chain.Length)
			{
				Current = chain.Start + index++;
				return true;
			}
			else
			{
				Current = chain.Start + chain.Length;
				return false;
			}
		}

		public void Reset() => index = 0;
	}
}

[ComVisible(true), DebuggerDisplay("Length = {Length}"), Serializable]
public class Queue<T> : ICollection, IReadOnlyCollection<T>, ICloneable, IDisposable
{
	private protected T[] _array;
	private protected int _start;
	private protected int _end;
	private protected int _size;
	private protected const int _MinimumGrow = 4;
	[NonSerialized]
	private protected readonly object _syncRoot = new();

	internal virtual int Capacity => _array.Length;

	public virtual int Length => _size;

	int System.Collections.ICollection.Count => Length;

	bool System.Collections.ICollection.IsSynchronized => false;

	object System.Collections.ICollection.SyncRoot => _syncRoot;

	public Queue() : this(32) { }

	public Queue(int capacity)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(capacity);
		_array = new T[capacity];
		_start = 0;
		_end = 0;
		_size = 0;
	}

	public Queue(IEnumerable<T> col) : this((col is null) ? throw new ArgumentNullException(nameof(col)) : col.TryGetLengthEasily(out var length) ? length : 32)
	{
		using var en = col.GetEnumerator();
		while (en.MoveNext())
			Enqueue(en.Current);
	}

	~Queue() => Dispose(false);

	public virtual void Clear()
	{
		if (_start < _end)
			Array.Clear(_array, _start, _size);
		else
		{
			Array.Clear(_array, _start, _array.Length - _start);
			Array.Clear(_array, 0, _end);
		}
		_start = 0;
		_end = 0;
		_size = 0;
	}

	public virtual object Clone()
	{
		Queue<T> q = new(_size) { _size = _size };
		var numToCopy = _size;
		var firstPart = (_array.Length - _start < numToCopy) ? _array.Length - _start : numToCopy;
		Array.Copy(_array, _start, q._array, 0, firstPart);
		numToCopy -= firstPart;
		if (numToCopy > 0)
			Array.Copy(_array, 0, q._array, _array.Length - _start, numToCopy);
		return q;
	}

	public virtual void CopyTo(Array array, int index)
	{
		ArgumentNullException.ThrowIfNull(array);
		if (array.Rank != 1)
			throw new RankException("Массив должен иметь одно измерение.");
		ArgumentOutOfRangeException.ThrowIfNegative(index);
		var arrayLen = array.Length;
		if (arrayLen - index < _size)
			throw new ArgumentException("Копируемая последовательность выходит за размер целевого массива.");
		var numToCopy = _size;
		if (numToCopy == 0)
			return;
		var firstPart = (_array.Length - _start < numToCopy) ? _array.Length - _start : numToCopy;
		Array.Copy(_array, _start, array, index, firstPart);
		numToCopy -= firstPart;
		if (numToCopy > 0)
			Array.Copy(_array, 0, array, index + _array.Length - _start, numToCopy);
	}

	public virtual void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}

	protected void Dispose(bool disposing)
	{
		_ = disposing;
		_array = default!;
		_start = 0;
		_end = 0;
		_size = 0;
	}

	public virtual void Enqueue(T obj)
	{
		if (_size == _array.Length)
		{
			var newCapacity = _array.Length * 2;
			if (newCapacity < _array.Length + _MinimumGrow)
				newCapacity = _array.Length + _MinimumGrow;
			SetCapacity(newCapacity);
		}
		_array[_end] = obj;
		_end = (_end + 1) % _array.Length;
		_size++;
	}

	public virtual T Dequeue()
	{
		if (_size == 0)
			throw new InvalidOperationException("Невозможно удалить элемент из очереди, так как она пуста.");
		var removed = _array[_start];
		_array[_start] = default!;
		_start = (_start + 1) % _array.Length;
		_size--;
		return removed;
	}

	public virtual bool Contains(T? obj)
	{
		var index = _start;
		var length = _size;
		while (length-- > 0)
		{
			if (obj is null && _array[index] is null)
				return true;
			else if (_array[index] is not null && (_array[index]?.Equals(obj) ?? false))
				return true;
			index = (index + 1) % _array.Length;
		}
		return false;
	}

	internal T GetElement(int i) => _array[(_start + i) % _array.Length];

	public virtual Enumerator GetEnumerator() => new(this);

	IEnumerator<T> IEnumerable<T>.GetEnumerator() => GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

	public virtual T Peek()
	{
		if (_size == 0)
			throw new InvalidOperationException("Невозможно получить ближайший элемент в очереди, так как она пуста.");
		return _array[_start];
	}

	private protected void SetCapacity(int capacity)
	{
		if (Capacity == capacity)
			return;
		var newArray = new T[capacity];
		if (_size > 0)
		{
			if (_start < _end)
				Array.Copy(_array, _start, newArray, 0, _size);
			else
			{
				Array.Copy(_array, _start, newArray, 0, _array.Length - _start);
				Array.Copy(_array, 0, newArray, _array.Length - _start, _end);
			}
		}
		_array = newArray;
		_start = 0;
		_end = (_size == capacity) ? 0 : _size;
	}

	public virtual T[] ToArray()
	{
		var arr = new T[_size];
		if (_size == 0)
			return arr;
		if (_start < _end)
			Array.Copy(_array, _start, arr, 0, _size);
		else
		{
			Array.Copy(_array, _start, arr, 0, _array.Length - _start);
			Array.Copy(_array, 0, arr, _array.Length - _start, _end);
		}
		return arr;
	}

	public virtual void TrimExcess() => SetCapacity(_size);

	public virtual bool TryDequeue(out T value)
	{
		if (_size == 0)
		{
			value = default!;
			return false;
		}
		else
		{
			value = Dequeue();
			return true;
		}
	}

	public virtual bool TryPeek(out T value)
	{
		if (_size == 0)
		{
			value = default!;
			return false;
		}
		else
		{
			value = Peek();
			return true;
		}
	}

	[Serializable]
	public struct Enumerator : IEnumerator<T>
	{
		private readonly Queue<T> queue;
		private int index;
		private T current;

		public readonly T Current
		{
			get
			{
				if (index == 0 || index == queue._size + 1)
					throw new InvalidOperationException("Указатель находится за границей коллекции.");
				return current;
			}
		}

		readonly object IEnumerator.Current
		{
			get
			{
				if (index == 0 || index == queue._size + 1)
					throw new InvalidOperationException("Указатель находится за границей коллекции.");
				return Current!;
			}
		}

		internal Enumerator(Queue<T> queue)
		{
			this.queue = queue;
			index = 0;
			current = default!;
		}

		public readonly void Dispose()
		{
		}

		public bool MoveNext()
		{
			if (index < queue._size)
			{
				current = queue.GetElement(index++);
				return true;
			}
			return MoveNextRare();
		}

		private bool MoveNextRare()
		{
			index = queue._size + 1;
			current = default!;
			return false;
		}

		void IEnumerator.Reset()
		{
			index = 0;
			current = default!;
		}
	}
}

[ComVisible(true), DebuggerDisplay("Length = {Length}"), Serializable]
public class LimitedQueue<T> : Queue<T>
{
	public LimitedQueue(int capacity) : base(capacity) { }

	public LimitedQueue(IEnumerable<T> col) : base(col) => SetCapacity(Length);

	public virtual bool IsFull => Length == Capacity;

	public override void Enqueue(T obj)
	{
		if (IsFull)
			base.Dequeue();
		base.Enqueue(obj);
	}

	public virtual void Enqueue(T obj, G.ICollection<T> receiver)
	{
		if (IsFull)
			receiver.Add(base.Dequeue());
		base.Enqueue(obj);
	}
}

[ComVisible(true), DebuggerDisplay("Length = {Length}"), Serializable]
public class Slice<T> : BaseMutableIndexable<T, Slice<T>>
{
	private protected readonly G.IList<T>? _base;
	private protected readonly G.IReadOnlyList<T>? _base2;
	private protected readonly int _start;

	public Slice() : this(Array.Empty<T>()) { }

	public Slice(G.IList<T> @base) : this(@base, 0, @base.Count) { }

	public Slice(G.IList<T> @base, Index start) : this(@base, start.GetOffset(@base.Count)) { }

	public Slice(G.IList<T> @base, int start) : this(@base, start, @base.Count - start) { }

	public Slice(G.IList<T> @base, int start, int length) : this(@base, null, start, length) { }

	public Slice(G.IList<T> @base, Range range) : this(range.End.GetOffset(@base.Count) > @base.Count
		? throw new ArgumentException("Диапазон выходит за текущий размер коллекции.")
		: @base, CreateVar(range.GetOffsetAndLength(@base.Count), out var startAndLength).Offset, startAndLength.Length) { }

	public Slice(G.IReadOnlyList<T> @base) : this(@base, 0, @base.Count) { }

	public Slice(G.IReadOnlyList<T> @base, Index start) : this(@base, start.GetOffset(@base.Count)) { }

	public Slice(G.IReadOnlyList<T> @base, int start) : this(@base, start, @base.Count - start) { }

	public Slice(G.IReadOnlyList<T> @base, int start, int length) : this(null, @base, start, length) { }

	public Slice(G.IReadOnlyList<T> @base, Range range) : this(range.End.GetOffset(@base.Count) > @base.Count
		? throw new ArgumentException("Диапазон выходит за текущий размер коллекции.")
		: @base, CreateVar(range.GetOffsetAndLength(@base.Count), out var startAndLength).Offset, startAndLength.Length) { }

	public Slice(List<T> @base) : this(@base, 0, @base.Length) { }

	public Slice(List<T> @base, Index start) : this(@base, start.GetOffset(@base.Length)) { }

	public Slice(List<T> @base, int start) : this(@base, start, @base.Length - start) { }

	public Slice(List<T> @base, int start, int length) : this(@base, null, start, length) { }

	public Slice(List<T> @base, Range range) : this(range.End.GetOffset(@base.Length) > @base.Length
		? throw new ArgumentException("Диапазон выходит за текущий размер коллекции.")
		: @base, CreateVar(range.GetOffsetAndLength(@base.Length), out var startAndLength).Offset, startAndLength.Length) { }

	public Slice(T[] @base) : this(@base, 0, @base.Length) { }

	public Slice(T[] @base, Index start) : this(@base, start.GetOffset(@base.Length)) { }

	public Slice(T[] @base, int start) : this(@base, start, @base.Length - start) { }

	public Slice(T[] @base, int start, int length) : this(@base, null, start, length) { }

	public Slice(T[] @base, Range range) : this(range.End.GetOffset(@base.Length) > @base.Length
		? throw new ArgumentException("Диапазон выходит за текущий размер коллекции.")
		: @base, CreateVar(range.GetOffsetAndLength(@base.Length), out var startAndLength).Offset, startAndLength.Length) { }

	private protected Slice(G.IList<T>? @base, G.IReadOnlyList<T>? base2, int start, int length)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(start);
		ArgumentOutOfRangeException.ThrowIfNegative(length);
		if (start + length > (@base?.Count ?? base2?.Count ?? 0))
			throw new ArgumentException("Диапазон выходит за текущий размер коллекции.");
		if (@base is null && base2 is null)
			throw new ArgumentNullException(nameof(@base));
		if (@base is Slice<T> slice)
		{
			_base = slice._base;
			_base2 = slice._base2;
			_start = slice._start + start;
			_size = length;
		}
		else if (base2 is Slice<T> slice2)
		{
			_base = slice2._base;
			_base2 = slice2._base2;
			_start = slice2._start + start;
			_size = length;
		}
		else
		{
			_base = @base;
			_base2 = @base2;
			_start = start;
			_size = length;
		}
	}

	public override int Length => _size;

	public override Memory<T> AsMemory(int index, int length)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(index);
		ArgumentOutOfRangeException.ThrowIfNegative(length);
		if (index + length > _size)
			throw new ArgumentException("Диапазон выходит за текущий размер коллекции.");
		return ((IEnumerable<T>?)_base ?? _base2
			?? throw new InvalidOperationException("Невозможно выполнить эту операцию, так как срез пуст."))
			.AsMemory(_start + index, length);
	}

	public override Span<T> AsSpan(int index, int length)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(index);
		ArgumentOutOfRangeException.ThrowIfNegative(length);
		if (index + length > _size)
			throw new ArgumentException("Диапазон выходит за текущий размер коллекции.");
		return ((IEnumerable<T>?)_base ?? _base2
			?? throw new InvalidOperationException("Невозможно выполнить эту операцию, так как срез пуст."))
			.AsSpan(_start + index, length);
	}

	protected override void CopyToInternal(int index, T[] array, int arrayIndex, int length)
	{
		if (_base is BaseIndexable<T> collection)
			collection.CopyTo(_start + index, array, arrayIndex, length);
		else if (_base is T[] array2)
			Array.Copy(array2, _start + index, array, arrayIndex, length);
		else if (_base is not null)
		{
			var start = _start + index;
			var end = start + length;
			for (var i = start; i < end; i++)
				array[arrayIndex++] = _base[i];
		}
		else if (_base2 is BaseIndexable<T> collection2)
			collection2.CopyTo(_start + index, array, arrayIndex, length);
		else if (_base2 is not null)
		{
			var start = _start + index;
			var end = start + length;
			for (var i = start; i < end; i++)
				array[arrayIndex++] = _base2[i];
		}
		else
			throw new InvalidOperationException("Невозможно выполнить эту операцию, так как срез пуст.");
	}

	protected override void DisposeInternal() { }

	protected override T GetInternal(int index)
	{
		if (_base is BaseIndexable<T> collection)
			return collection[_start + index];
		else if (_base is not null)
			return _base[_start + index];
		else if (_base2 is BaseIndexable<T> collection2)
			return collection2[_start + index];
		else if (_base2 is not null)
			return _base2[_start + index];
		else
			throw new InvalidOperationException("Невозможно выполнить эту операцию, так как срез пуст.");
	}

	protected override Slice<T> GetRangeInternal(int index, int length) => GetSliceInternal(index, length);

	protected override Slice<T> GetSliceInternal(int index, int length) => new(_base, _base2, _start + index, length);

	protected override int IndexOfInternal(T item, int index, int length)
	{
		if (_base is BaseIndexable<T> collection)
			return CreateVar(collection.IndexOf(item, _start + index, length), out var foundIndex) >= 0
				? foundIndex - _start : foundIndex;
		else if (_base is T[] array)
			return CreateVar(Array.IndexOf(array, item, _start + index, length), out var foundIndex) >= 0
				? foundIndex - _start : foundIndex;
		else if (_base2 is BaseIndexable<T> collection2)
			return CreateVar(collection2.IndexOf(item, _start + index, length), out var foundIndex) >= 0
				? foundIndex - _start : foundIndex;
		else
		{
			for (var i = _start + index; i < _start + index + length; i++)
				if ((_base is not null ? _base[i] : _base2 is not null ? _base2[i]
					: throw new InvalidOperationException("Невозможно выполнить эту операцию, так как срез пуст."))
					?.Equals(item) ?? item is null)
					return i - _start;
			return -1;
		}
	}

	protected override int LastIndexOfInternal(T item, int index, int length)
	{
		if (_base is BaseIndexable<T> collection)
			return CreateVar(collection.LastIndexOf(item, _start + index, length), out var foundIndex) >= 0
				? foundIndex - _start : foundIndex;
		else if (_base is T[] array)
			return CreateVar(Array.LastIndexOf(array, item, _start + index, length), out var foundIndex) >= 0
				? foundIndex - _start : foundIndex;
		else if (_base2 is BaseIndexable<T> collection2)
			return CreateVar(collection2.LastIndexOf(item, _start + index, length), out var foundIndex) >= 0
				? foundIndex - _start : foundIndex;
		else
		{
			var endIndex = _start + index - length + 1;
			for (var i = _start + index; i >= endIndex; i--)
				if ((_base is not null ? _base[i] : _base2 is not null ? _base2[i]
					: throw new InvalidOperationException("Невозможно выполнить эту операцию, так как срез пуст."))
					?.Equals(item) ?? item is null)
					return i - _start;
			return -1;
		}
	}

	protected override void SetInternal(int index, T value)
	{
		if (_base is BaseIndexable<T> collection)
			collection[_start + index] = value;
		else if (_base is not null)
			_base[_start + index] = value;
		else if (_base2 is BaseIndexable<T> collection2)
			collection2[_start + index] = value;
		else if (_base2 is not null)
			throw new InvalidOperationException("Невозможно выполнить эту операцию, так как коллекция, на которой"
				+ " основан срез, доступна только для чтения.");
		else
			throw new InvalidOperationException("Невозможно выполнить эту операцию, так как срез пуст.");
	}
}

[ComVisible(true), DebuggerDisplay("Length = {Length}"), Serializable]
public class Stack<T> : IEnumerable<T>, ICollection, IReadOnlyCollection<T>, IDisposable
{
	private protected T[] _array;	// Storage for stack elements
	private protected int _size;	// Number of items in the stack.
	private protected static readonly Queue<Stack<T>> pool = new(256);
	private protected static readonly object globalLockObj = new();
	[NonSerialized]
	private protected object _syncRoot = new();

	private protected const int _defaultCapacity = 32;

	public Stack() : this(_defaultCapacity) { }

	public Stack(int capacity)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(capacity);
		_array = new T[capacity];
		_size = 0;
	}

	public Stack(IEnumerable<T> collection)
	{
		ArgumentNullException.ThrowIfNull(collection);
		if (collection is G.ICollection<T> c)
		{
			var length = c.Count;
			_array = new T[length];
			c.CopyTo(_array, 0);
			_size = length;
		}
		else
		{
			_size = 0;
			_array = new T[_defaultCapacity];
			using var en = collection.GetEnumerator();
			while (en.MoveNext())
				Push(en.Current);
		}
	}

	public Stack(params T[] array)
	{
		ArgumentNullException.ThrowIfNull(array);
		_size = array.Length;
		_array = [.. array];
	}

	public Stack(int capacity, params T[] array)
	{
		ArgumentNullException.ThrowIfNull(array);
		_size = array.Length;
		if (array.Length > capacity)
			_array = [.. array];
		else
		{
			_array = new T[capacity];
			Array.Copy(array, _array, array.Length);
		}
	}

	public virtual int Length => _size;

	bool System.Collections.ICollection.IsSynchronized => false;

	object System.Collections.ICollection.SyncRoot
	{
		get
		{
			if (_syncRoot is null)
				Interlocked.CompareExchange<object>(ref _syncRoot!, new(), new());
			return _syncRoot;
		}
	}

	public virtual void Clear()
	{
		Array.Clear(_array, 0, _size); // Don't2 need to doc this but we clear the elements so that the gc can reclaim the references.
		_size = 0;
	}

	public virtual bool Contains(T? item)
	{
		var length = _size;
		var c = EqualityComparer<T>.Default;
		while (length-- > 0)
			if (item is null)
			{
				if (_array[length] is null)
					return true;
			}
			else if (_array[length] is not null && c.Equals(_array[length], item))
				return true;
		return false;
	}

	public virtual void CopyTo(T[] array, int arrayIndex)
	{
		ArgumentNullException.ThrowIfNull(array);
		if (arrayIndex < 0 || arrayIndex > array.Length)
			throw new ArgumentOutOfRangeException(nameof(arrayIndex));
		if (array.Length - arrayIndex < _size)
			throw new ArgumentException("Копируемая последовательность выходит за размер целевого массива.");
		Array.Copy(_array, 0, array, arrayIndex, _size);
		Array.Reverse(array, arrayIndex, _size);
	}

	void System.Collections.ICollection.CopyTo(Array array, int index)
	{
		ArgumentNullException.ThrowIfNull(array);
		if (array.Rank != 1)
			throw new RankException("Массив должен иметь одно измерение.");
		if (array.GetLowerBound(0) != 0)
			throw new ArgumentException("Нижняя граница массива должна быть равной нулю.", nameof(array));
		if (index < 0 || index > array.Length)
			throw new ArgumentOutOfRangeException(nameof(index));
		if (array.Length - index < _size)
			throw new ArgumentException("Копируемая последовательность выходит за размер целевого массива.");
		try
		{
			Array.Copy(_array, 0, array, index, _size);
			Array.Reverse(array, index, _size);
		}
		catch (ArrayTypeMismatchException)
		{
			throw new ArgumentException("Ошибка, такой тип массива не подходит для копирования этой коллекции.", nameof(array));
		}
	}

	public virtual void Dispose()
	{
		if (_size != 0)
			Clear();
		lock (globalLockObj)
			pool.Enqueue(this);
		GC.SuppressFinalize(this);
	}

	public virtual Enumerator GetEnumerator() => new(this);

	IEnumerator<T> IEnumerable<T>.GetEnumerator() => GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

	internal static Stack<T> GetNew(int capacity)
	{
		lock (globalLockObj)
			return pool.TryDequeue(out var stack) ? stack : new(capacity);
	}

	public virtual T Peek()
	{
		if (_size == 0)
			throw new InvalidOperationException("Невозможно получить ближайший элемент в стеке, так как он пуст.");
		return _array[_size - 1];
	}

	public virtual T Pop()
	{
		if (_size == 0)
			throw new InvalidOperationException("Невозможно удалить элемент из стека, так как он пуст.");
		var item = _array[--_size];
		_array[_size] = default!;	 // Free memory quicker.
		return item;
	}

	public virtual void Push(T item)
	{
		if (_size == _array.Length)
		{
			var newArray = GC.AllocateUninitializedArray<T>((_array.Length == 0) ? _defaultCapacity : 2 * _array.Length);
			Array.Copy(_array, 0, newArray, 0, _size);
			_array = newArray;
		}
		_array[_size++] = item;
	}

	public virtual T[] ToArray()
	{
		var array = GC.AllocateUninitializedArray<T>(_size);
		for (var i = 0; i < _size; i++)
			array[i] = _array[i];
		return array;
	}

	public virtual void TrimExcess()
	{
		var threshold = (int)(_array.Length * 0.9);
		if (_size < threshold)
		{
			var newarray = GC.AllocateUninitializedArray<T>(_size);
			Array.Copy(_array, 0, newarray, 0, _size);
			_array = newarray;
		}
	}

	public virtual bool TryPeek(out T value)
	{
		if (_size == 0)
		{
			value = default!;
			return false;
		}
		else
		{
			value = Peek();
			return true;
		}
	}

	public virtual bool TryPop(out T value)
	{
		if (_size == 0)
		{
			value = default!;
			return false;
		}
		else
		{
			value = Pop();
			return true;
		}
	}

	[Serializable()]
	public struct Enumerator : IEnumerator<T>, IEnumerator
	{
		private readonly Stack<T> stack;
		private int index;
		private T current;

		internal Enumerator(Stack<T> stack)
		{
			this.stack = stack;
			index = 0;
			current = default!;
		}

		public readonly T Current => current;

		readonly object IEnumerator.Current => Current!;

		public void Dispose() => index = stack._size + 1;

		public bool MoveNext()
		{
			if (index < stack._size)
			{
				current = stack._array[index++];
				return true;
			}
			return MoveNextRare();
		}

		private bool MoveNextRare()
		{
			index = stack._size + 1;
			current = default!;
			return false;
		}

		void IEnumerator.Reset()
		{
			index = -2;
			current = default!;
		}
	}
}
