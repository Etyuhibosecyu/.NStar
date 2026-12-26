using System.Threading;

namespace NStar.Core.Tests;

[TestClass]
public class BitListTests
{
	[TestMethod]
	public void ComplexTest()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		var bytes = new byte[40];
		random.NextBytes(bytes);
		var length = 10;
		var sourceIndex = 36;
		var destinationIndex = 61;
		BitList bitList;
		BitList bitList2;
		PerformIteration();
		for (var i = 0; i < 1000; i++)
		{
			random.NextBytes(bytes);
			length = random.Next(97);
			sourceIndex = random.Next(bytes.Length * BitsPerByte - length + 1);
			destinationIndex = random.Next(bytes.Length * BitsPerByte - length + 1);
			PerformIteration();
		}
		void PerformIteration()
		{
			bitList = new(bytes);
			bitList2 = new(bitList);
			bitList.CopyRangeTo(sourceIndex, bitList, destinationIndex, length);
			Assert.IsTrue(bitList[..destinationIndex].Equals(bitList2[..destinationIndex]));
			Assert.IsTrue(E.SequenceEqual(bitList[..destinationIndex], E.Take(bitList2, destinationIndex)));
			Assert.IsTrue(bitList[destinationIndex..(destinationIndex + length)].Equals(bitList2[sourceIndex..(sourceIndex + length)]));
			Assert.IsTrue(E.SequenceEqual(bitList[destinationIndex..(destinationIndex + length)], E.Take(E.Skip(bitList2, sourceIndex), length)));
			if (sourceIndex >= 1 && destinationIndex >= 1)
				Assert.AreEqual(bitList[(destinationIndex - 1)..(destinationIndex + length)].Equals(bitList2[(sourceIndex - 1)..(sourceIndex + length)]), E.SequenceEqual(bitList[(destinationIndex - 1)..(destinationIndex + length)], E.Take(E.Skip(bitList2, sourceIndex - 1), length + 1)));
			if (sourceIndex + length < bytes.Length * BitsPerByte - 1 && destinationIndex + length < bytes.Length * BitsPerByte - 1)
				Assert.AreEqual(bitList[destinationIndex..(destinationIndex + length + 1)].Equals(bitList2[sourceIndex..(sourceIndex + length + 1)]), E.SequenceEqual(bitList[destinationIndex..(destinationIndex + length + 1)], E.Take(E.Skip(bitList2, sourceIndex), length + 1)));
			Assert.IsTrue(bitList[(destinationIndex + length)..].Equals(bitList2[(destinationIndex + length)..]));
			Assert.IsTrue(E.SequenceEqual(bitList[(destinationIndex + length)..], E.Skip(bitList2, destinationIndex + length)));
		}
	}

	[TestMethod]
	public void ConstructionTest()
	{
		var seed = Lock(lockObj, Global.random.Next);
		var random = Lock(lockObj, () => new Random(seed));
		var random2 = Lock(lockObj, () => new Random(seed));
		var funcs = new[]
		{
			(Random random) => new BitList(), random => new(1600), random => new(1600, false),
			random => new(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next())),
			random => new(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => (uint)random.Next())),
			random => new(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next())),
			random => new(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()).AsSpan()),
			random => new(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => (uint)random.Next()).AsSpan()),
			random => new(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()).AsSpan()),
			random => new(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next())),
			random => new(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => random.Next())),
			random => new(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next())),
			random => new(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()).AsSpan()),
			random => new(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => random.Next()).AsSpan()),
			random => new(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()).AsSpan()),
			random => new((G.IEnumerable<uint>)RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next())),
			random => new((G.IEnumerable<int>)RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next())),
			random => new(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256))),
			random => new(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0)),
			random => new(100, RedStarSoftLinq.FillArray(random.Next(160, 1600), _ => random.Next(2) == 0)),
			random => new(1600, RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0)),
			random => new(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), x => x)),
			random => new(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()), x => x)),
			random => new(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), x => x)),
			random => new(E.Select(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)), x => x)),
			random => new(E.Select(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0), x => x)),
			random => new(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), _ => random.Next(10) == -1)),
			random => new(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()), _ => random.Next(10) == -1)),
			random => new(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), _ => random.Next(10) == -1)),
			random => new(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)), _ => random.Next(10) == -1)),
			random => new(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0), _ => random.Next(10) == -1)),
			random => new(new BitArray(1600)), random => new(new BitArray(1600, false)),
			random => new(new BitArray(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()))),
			random => new(new BitArray(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)))),
			random => new(new BitArray(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0))),
			random => new(new BitList()), random => new(new BitList(1600)), random => new(new BitList(1600, false)),
			random => new(new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()))),
			random => new(new BitList(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => (uint)random.Next()))),
			random => new(new BitList(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()))),
			random => new(new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()).AsSpan())),
			random => new(new BitList(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => (uint)random.Next()).AsSpan())),
			random => new(new BitList(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()).AsSpan())),
			random => new(new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()))),
			random => new(new BitList(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => random.Next()))),
			random => new(new BitList(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()))),
			random => new(new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()).AsSpan())),
			random => new(new BitList(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => random.Next()).AsSpan())),
			random => new(new BitList(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()).AsSpan())),
			random => new(new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()))),
			random => new(new BitList((G.IEnumerable<uint>)RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()))),
			random => new(new BitList((G.IEnumerable<int>)RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()))),
			random => new(new BitList(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)))),
			random => new(new BitList(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0))),
			random => new(new BitList(100, RedStarSoftLinq.FillArray(random.Next(160, 1600), _ => random.Next(2) == 0))),
			random => new(new BitList(1600, RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0))),
			random => new(new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), x => x))),
			random => new(new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()), x => x))),
			random => new(new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), x => x))),
			random => new(new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)), x => x))),
			random => new(new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0), x => x))),
			random => new(new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), _ => random.Next(10) == -1))),
			random => new(new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()), _ => random.Next(10) == -1))),
			random => new(new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), _ => random.Next(10) == -1))),
			random => new(new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)), _ => random.Next(10) == -1))),
			random => new(new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0), _ => random.Next(10) == -1))),
			random => new(new BitList(new BitArray(1600))), random => new(new BitList(new BitArray(1600, false))),
			random => new(new BitList(new BitArray(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next())))),
			random => new(new BitList(new BitArray(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256))))),
			random => new(new BitList(new BitArray(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0)))),
		};
		var array = new BitList[3200];
		for (var i = 0; i < array.Length; i++)
		{
			array[i] = funcs.Random(random)(random);
			var testBitList = funcs.Random(random2)(random2);
			Assert.IsTrue(array[i].Equals(testBitList));
			Assert.IsTrue(E.SequenceEqual(testBitList, array[i]));
			var testBitList2 = new BitList(E.ToArray(testBitList));
			testBitList.Dispose();
			Assert.IsTrue(array[i].Equals(testBitList2));
			Assert.IsTrue(E.SequenceEqual(testBitList2, array[i]));
			testBitList2.Dispose();
			var length = array[i].Length;
			for (var j = 0; j < 3200; j++)
			{
				array[i].Add(Lock(lockObj, () => Global.random.Next(2) == 0));
				Assert.IsGreaterThanOrEqualTo(array[i].Length, array[i].Capacity);
				Assert.AreEqual(array[i].Length, length + j + 1);
			}
		}
		Thread.Sleep(50);
		for (var i = 0; i < array.Length; i++)
			array[i].Add(Lock(lockObj, () => Global.random.Next(2) == 0));
	}

	[TestMethod]
	public void TestAdd()
	{
		var a = new BitList(bitList).Add(defaultBit);
		var b = new G.List<bool>(bitList) { defaultBit };
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
	}

	[TestMethod]
	public void TestAddSeries()
	{
		var a = bitList.ToBitList();
		a.AddSeries(true, 0);
		G.List<bool> b = new(bitList);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a.AddSeries(true, 3);
		b.AddRange([true, true, true]);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a.AddSeries(true, 101);
		b.AddRange(E.Repeat(true, 101));
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.AddSeries(true, -1));
		a.Replace(bitList);
		a.AddSeries(index => (index ^ index >> 1) % 2 == 1, 0);
		b.Clear();
		b.AddRange(bitList);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a.AddSeries(index => (index ^ index >> 1) % 2 == 1, 3);
		b.AddRange([false, true, true]);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a.AddSeries(index => (index ^ index >> 1) % 2 == 1, 101);
		b.AddRange(E.Select(E.Range(0, 101), index => (index ^ index >> 1) % 2 == 1));
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.AddSeries(index => (index ^ index >> 1) % 2 == 1, -1));
		a.Replace(bitList);
		a.AddSeries(0, index => (index ^ index >> 1) % 2 == 1);
		b.Clear();
		b.AddRange(bitList);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a.AddSeries(3, index => (index ^ index >> 1) % 2 == 1);
		b.AddRange([false, true, true]);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a.AddSeries(101, index => (index ^ index >> 1) % 2 == 1);
		b.AddRange(E.Select(E.Range(0, 101), index => (index ^ index >> 1) % 2 == 1));
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.AddSeries(-1, index => (index ^ index >> 1) % 2 == 1));
	}

	[TestMethod]
	public void TestAnd()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		for (var i = 0; i < 10000; i++)
		{
			BitArray leftArray = new(RedStarSoftLinq.FillArray(random.Next(0, 200), _ => (byte)random.Next(256)));
			BitArray rightArray = new(RedStarSoftLinq.FillArray(random.Next(0, 200), _ => (byte)random.Next(256)));
			rightArray.Length = leftArray.Length;
			BitList leftList = new(leftArray);
			BitList rightList = new(rightArray);
			leftArray.And(rightArray);
			leftList.And(rightList);
			Assert.IsTrue(RedStarSoftLinq.Equals(leftList, E.OfType<bool>(leftArray)));
			Assert.IsTrue(E.SequenceEqual(E.OfType<bool>(leftArray), leftList));
			Assert.IsTrue(RedStarSoftLinq.Equals(rightList, E.OfType<bool>(rightArray)));
			Assert.IsTrue(E.SequenceEqual(E.OfType<bool>(rightArray), rightList));
		}
	}

	[TestMethod]
	public void TestAppend()
	{
		var a = new BitList(bitList);
		var b = a.Append(defaultBit);
		var c = E.Append(new G.List<bool>(bitList), defaultBit);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
	}

	[TestMethod]
	public void TestBreakFilter()
	{
		var a = new BitList(bitList).Insert(3, shortBitList);
		var b = a.BreakFilter(x => x ^ bitList[25], out var c);
		var d = new G.List<bool>(bitList);
		d.InsertRange(3, shortBitList);
		var e = E.Where(d, x => x ^ bitList[25]);
		var f = E.Where(d, x => !x ^ bitList[25]);
		Assert.IsTrue(a.Equals(d));
		Assert.IsTrue(E.SequenceEqual(d, a));
		Assert.IsTrue(b.Equals(e));
		Assert.IsTrue(E.SequenceEqual(e, b));
		Assert.IsTrue(c.Equals(f));
		Assert.IsTrue(E.SequenceEqual(f, c));
		b = a.BreakFilter((x, index) => index >= 11, out c);
		e = E.Where(d, (x, index) => index >= 11);
		f = E.Where(d, (x, index) => index < 11);
		Assert.IsTrue(a.Equals(d));
		Assert.IsTrue(E.SequenceEqual(d, a));
		Assert.IsTrue(b.Equals(e));
		Assert.IsTrue(E.SequenceEqual(e, b));
		Assert.IsTrue(c.Equals(f));
		Assert.IsTrue(E.SequenceEqual(f, c));
	}

	[TestMethod]
	public void TestBreakFilterInPlace()
	{
		var a = new BitList(bitList).Insert(3, shortBitList);
		var b = a.BreakFilterInPlace(x => x ^ bitList[25], out var c);
		var d = new G.List<bool>(bitList);
		d.InsertRange(3, shortBitList);
		var e = E.ToList(E.Where(d, x => !x ^ bitList[25]));
		d = E.ToList(E.Where(d, x => x ^ bitList[25]));
		BaseListTests<bool, BitList>.BreakFilterInPlaceAsserts(a, b, c, d, e);
		a = new BitList(bitList).Insert(3, shortBitList);
		b = a.BreakFilterInPlace((x, index) => index >= 11, out c);
		d = new G.List<bool>(bitList);
		d.InsertRange(3, shortBitList);
		e = E.ToList(E.Where(d, (x, index) => index < 11));
		d = E.ToList(E.Where(d, (x, index) => index >= 11));
		BaseListTests<bool, BitList>.BreakFilterInPlaceAsserts(a, b, c, d, e);
	}

	[TestMethod]
	public void TestClear()
	{
		var a = new BitList(bitList);
		a.Clear(2, 4);
		var b = new G.List<bool>(bitList);
		for (var i = 0; i < 4; i++)
			b[2 + i] = default!;
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
	}

	[TestMethod]
	public void TestCompare()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		for (var i = 0; i < 1000; i++)
		{
			var a = new BitList(E.Select(E.Range(0, random.Next(3, 3000)), _ => random.Next(2) == 0));
			var b = new BitList(a);
			var n = random.Next(0, a.Length);
			do
				b[n] = random.Next(2) == 0;
			while (b[n] == a[n]);
			Assert.AreEqual(n, a.Compare(b));
			a = new(E.Select(E.Range(0, random.Next(5, 3000)), _ => random.Next(2) == 0));
			b = new(a);
			n = random.Next(2, a.Length);
			do
				b[n] = random.Next(2) == 0;
			while (b[n] == a[n]);
			Assert.AreEqual(n - 1, a.Compare(b, n - 1));
			a = new(E.Select(E.Range(0, random.Next(5, 3000)), _ => random.Next(2) == 0));
			b = new(a);
			var length = a.Length;
			n = random.Next(2, a.Length);
			do
				b[n] = random.Next(2) == 0;
			while (b[n] == a[n]);
			int index = random.Next(2, 50), otherIndex = random.Next(2, 50);
			a.Insert(0, E.Select(E.Range(0, index), _ => random.Next(2) == 0));
			b.Insert(0, E.Select(E.Range(0, otherIndex), _ => random.Next(2) == 0));
			Assert.AreEqual(n, a.Compare(index, b, otherIndex));
			Assert.AreEqual(n, a.Compare(index, b, otherIndex, length));
		}
	}

	[TestMethod]
	public void TestConcat()
	{
		var a = new BitList(bitList);
		var b = a.Concat(defaultBitCollection);
		var c = E.Concat(new G.List<bool>(bitList), defaultBitCollection);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
	}

	[TestMethod]
	public void TestContains()
	{
		var a = new BitList(bitList2);
		var b = a.Contains(true);
		Assert.IsTrue(b);
		b = a.Contains(false, 65);
		Assert.IsTrue(b);
		b = a.Contains(false, 65, 32);
		Assert.IsFalse(b);
		b = a.Contains(new G.List<bool>() { false, true, true });
		Assert.IsTrue(b);
		b = a.Contains(new G.List<bool>() { false, true, false }, 3, 3);
		Assert.IsFalse(b);
		Assert.ThrowsExactly<ArgumentNullException>(() => a.Contains((G.IEnumerable<bool>)null!));
	}

	[TestMethod]
	public void TestContainsAny()
	{
		var a = new BitList(bitList);
		var b = a.ContainsAny(new G.List<bool>() { false, true, true });
		Assert.IsTrue(b);
		b = a.ContainsAny(new G.List<bool>() { true, true, false });
		Assert.IsTrue(b);
		b = a.ContainsAny(new G.List<bool>() { false, false, false }, 65);
		Assert.IsFalse(b);
	}

	[TestMethod]
	public void TestContainsAnyExcluding()
	{
		var a = new BitList(bitList);
		var b = a.ContainsAnyExcluding(new G.List<bool>() { false, true, true });
		Assert.IsFalse(b);
		b = a.ContainsAnyExcluding(new G.List<bool>() { false, false, false }, 65);
		Assert.IsTrue(b);
		b = a.ContainsAnyExcluding(a);
		Assert.IsFalse(b);
	}

	[TestMethod]
	public void TestConvert()
	{
		var a = new BitList(bitList);
		var b = a.Convert((x, index) => (x, index));
		var c = E.Select(new G.List<bool>(bitList), (x, index) => (x, index));
		var d = a.Convert(x => x + "A");
		var e = E.Select(new G.List<bool>(bitList), x => x + "A");
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		Assert.IsTrue(d.Equals(e));
		Assert.IsTrue(E.SequenceEqual(e, d));
	}

	[TestMethod]
	public void TestCopyTo()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		for (var i = 0; i < 10000; i++)
		{
			var array = RedStarSoftLinq.FillArray(random.Next(0, 113), x => random.Next(2) == 0);
			var a = new BitList(array);
			var b = RedStarSoftLinq.FillArray(128, x => random.Next(2) == 0);
			var b2 = (bool[])b.Clone();
			var c = (bool[])b.Clone();
			var c2 = (bool[])b.Clone();
			a.CopyTo(b);
			new G.List<bool>(array).CopyTo(b2);
			a.CopyTo(c, 3);
			new G.List<bool>(array).CopyTo(c2, 3);
			Assert.IsTrue(a.Equals(array));
			Assert.IsTrue(E.SequenceEqual(array, a));
			Assert.IsTrue(E.SequenceEqual(b2, b));
			Assert.IsTrue(E.SequenceEqual(c2, c));
			var b3 = (Array)RedStarSoftLinq.FillArray(128, x => random.Next(2) == 0);
			b2 = (bool[])b3.Clone();
			var c3 = (Array)b3.Clone();
			c2 = (bool[])b3.Clone();
			a.CopyTo(b3, 0);
			new G.List<bool>(array).CopyTo(b2);
			a.CopyTo(c3, 3);
			new G.List<bool>(array).CopyTo(c2, 3);
			Assert.IsTrue(a.Equals(array));
			Assert.IsTrue(E.SequenceEqual(array, a));
			Assert.IsTrue(E.SequenceEqual(b2, (bool[])b3));
			Assert.IsTrue(E.SequenceEqual(c2, (bool[])c3));
		}
		Assert.ThrowsExactly<RankException>(() => new BitList(bitList).CopyTo(new bool[128, 128], 0));
		Assert.ThrowsExactly<ArrayTypeMismatchException>(() => new BitList(bitList).CopyTo(new long[128], 0));
		Assert.ThrowsExactly<ArgumentException>(() => new BitList(bitList).CopyTo(new bool[128], 77));
	}

	[TestMethod]
	public void TestEndsWith()
	{
		var a = new BitList(bitList);
		var b = a.EndsWith(new G.List<bool>() { true });
		Assert.IsTrue(b);
		b = a.EndsWith(new G.List<bool>() { true, true, true });
		Assert.IsTrue(b);
		b = a.EndsWith(new G.List<bool>() { true, true, false });
		Assert.IsFalse(b);
		b = a.EndsWith(new G.List<bool>() { false, false, false });
		Assert.IsFalse(b);
	}

	[TestMethod]
	public void TestEquals()
	{
		var a = new BitList(bitList);
		var b = a.Contains(true);
		Assert.IsTrue(b);
		b = a.Equals(new G.List<bool>() { false, false, false }, 2);
		Assert.IsTrue(b);
		b = a.Equals(new G.List<bool>() { false, true, false }, 2);
		Assert.IsFalse(b);
		b = a.Equals(new G.List<bool>() { false, true, true }, 3);
		Assert.IsFalse(b);
		b = a.Equals(new G.List<bool>() { false, true, true }, 2, true);
		Assert.IsFalse(b);
	}

	[TestMethod]
	public void TestEquals2()
	{
		var seed = Lock(lockObj, Global.random.Next);
		var random = Lock(lockObj, () => new Random(seed));
		var random2 = Lock(lockObj, () => new Random(seed));
		var random3 = Lock(lockObj, () => new Random(seed));
		var funcs = new[]
		{
			(Random random) => new BitList(), random => new(1600), random => new(1600, false),
			random => new(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next())),
			random => new(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => (uint)random.Next())),
			random => new(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next())),
			random => new(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()).AsSpan()),
			random => new(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => (uint)random.Next()).AsSpan()),
			random => new(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()).AsSpan()),
			random => new(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next())),
			random => new(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => random.Next())),
			random => new(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next())),
			random => new(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()).AsSpan()),
			random => new(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => random.Next()).AsSpan()),
			random => new(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()).AsSpan()),
			random => new((G.IEnumerable<uint>)RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next())),
			random => new((G.IEnumerable<int>)RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next())),
			random => new(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256))),
			random => new(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0)),
			random => new(100, RedStarSoftLinq.FillArray(random.Next(160, 1600), _ => random.Next(2) == 0)),
			random => new(1600, RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0)),
			random => new(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), x => x)),
			random => new(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()), x => x)),
			random => new(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), x => x)),
			random => new(E.Select(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)), x => x)),
			random => new(E.Select(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0), x => x)),
			random => new(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), _ => random3.Next(10) == -1)),
			random => new(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()), _ => random3.Next(10) == -1)),
			random => new(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), _ => random3.Next(10) == -1)),
			random => new(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)), _ => random3.Next(10) == -1)),
			random => new(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0), _ => random3.Next(10) == -1)),
			random => new(new BitArray(1600)), random => new(new BitArray(1600, false)),
			random => new(new BitArray(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()))),
			random => new(new BitArray(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)))),
			random => new(new BitArray(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0))),
			random => new(new BitList()), random => new(new BitList(1600)), random => new(new BitList(1600, false)),
			random => new(new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()))),
			random => new(new BitList(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => (uint)random.Next()))),
			random => new(new BitList(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()))),
			random => new(new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()).AsSpan())),
			random => new(new BitList(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => (uint)random.Next()).AsSpan())),
			random => new(new BitList(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()).AsSpan())),
			random => new(new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()))),
			random => new(new BitList(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => random.Next()))),
			random => new(new BitList(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()))),
			random => new(new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()).AsSpan())),
			random => new(new BitList(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => random.Next()).AsSpan())),
			random => new(new BitList(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()).AsSpan())),
			random => new(new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()))),
			random => new(new BitList((G.IEnumerable<uint>)RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()))),
			random => new(new BitList((G.IEnumerable<int>)RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()))),
			random => new(new BitList(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)))),
			random => new(new BitList(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0))),
			random => new(new BitList(100, RedStarSoftLinq.FillArray(random.Next(160, 1600), _ => random.Next(2) == 0))),
			random => new(new BitList(1600, RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0))),
			random => new(new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), x => x))),
			random => new(new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()), x => x))),
			random => new(new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), x => x))),
			random => new(new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)), x => x))),
			random => new(new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0), x => x))),
			random => new(new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), _ => random3.Next(10) == -1))),
			random => new(new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()), _ => random3.Next(10) == -1))),
			random => new(new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), _ => random3.Next(10) == -1))),
			random => new(new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)), _ => random3.Next(10) == -1))),
			random => new(new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0), _ => random3.Next(10) == -1))),
			random => new(new BitList(new BitArray(1600))), random => new(new BitList(new BitArray(1600, false))),
			random => new(new BitList(new BitArray(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next())))),
			random => new(new BitList(new BitArray(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256))))),
			random => new(new BitList(new BitArray(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0)))),
		};
		var funcs2 = new[]
		{
			(Random random) => (IEnumerable?)null, random => (G.IEnumerable<bool>)[], random => E.Repeat(false, 1600),
			random => RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()),
			random => RedStarSoftLinq.FillArray(random.Next(5, 50), _ => (uint)random.Next()).ToList().Resize(4).ToArray(),
			random => RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()).ToList().Resize(50).ToArray(),
			random => RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()),
			random => RedStarSoftLinq.FillArray(random.Next(5, 50), _ => (uint)random.Next()).ToList().Resize(4).ToArray(),
			random => RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()).ToList().Resize(50).ToArray(),
			random => RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()),
			random => RedStarSoftLinq.FillArray(random.Next(5, 50), _ => random.Next()).ToList().Resize(4).ToArray(),
			random => RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()).ToList().Resize(50).ToArray(),
			random => RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()),
			random => RedStarSoftLinq.FillArray(random.Next(5, 50), _ => random.Next()).ToList().Resize(4).ToArray(),
			random => RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()).ToList().Resize(50).ToArray(),
			random => RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()),
			random => RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()),
			random => RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)),
			random => RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0),
			random => RedStarSoftLinq.FillArray(random.Next(160, 1600), _ => random.Next(2) == 0).ToList().Resize(100).ToArray(),
			random => RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0).ToList().Resize(1600).ToArray(),
			random => E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), x => x),
			random => E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()), x => x),
			random => E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), x => x),
			random => E.Select(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)), x => x),
			random => E.Select(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0), x => x),
			random => E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), _ => random3.Next(10) == -1),
			random => E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()), _ => random3.Next(10) == -1),
			random => E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), _ => random3.Next(10) == -1),
			random => E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)), _ => random3.Next(10) == -1),
			random => E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0), _ => random3.Next(10) == -1),
			random => new BitArray(1600), random => new BitArray(1600, false),
			random => new BitArray(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next())),
			random => new BitArray(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256))),
			random => new BitArray(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0)),
			random => new BitList(), random => new BitList(1600), random => new BitList(1600, false),
			random => new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next())),
			random => new BitList(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => (uint)random.Next())),
			random => new BitList(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next())),
			random => new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()).AsSpan()),
			random => new BitList(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => (uint)random.Next()).AsSpan()),
			random => new BitList(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()).AsSpan()),
			random => new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next())),
			random => new BitList(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => random.Next())),
			random => new BitList(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next())),
			random => new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()).AsSpan()),
			random => new BitList(100, RedStarSoftLinq.FillArray(random.Next(5, 50), _ => random.Next()).AsSpan()),
			random => new BitList(1600, RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()).AsSpan()),
			random => new BitList(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next())),
			random => new BitList((G.IEnumerable<uint>)RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next())),
			random => new BitList((G.IEnumerable<int>)RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next())),
			random => new BitList(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256))),
			random => new BitList(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0)),
			random => new BitList(100, RedStarSoftLinq.FillArray(random.Next(160, 1600), _ => random.Next(2) == 0)),
			random => new BitList(1600, RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0)),
			random => new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), x => x)),
			random => new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()), x => x)),
			random => new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), x => x)),
			random => new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)), x => x)),
			random => new BitList(E.Select(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0), x => x)),
			random => new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), _ => random3.Next(10) == -1)),
			random => new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => (uint)random.Next()), _ => random3.Next(10) == -1)),
			random => new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()), _ => random3.Next(10) == -1)),
			random => new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)), _ => random3.Next(10) == -1)),
			random => new BitList(E.SkipWhile(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0), _ => random3.Next(10) == -1)),
			random => new BitList(new BitArray(1600)), random => new BitList(new BitArray(1600, false)),
			random => new BitList(new BitArray(RedStarSoftLinq.FillArray(random.Next(50), _ => random.Next()))),
			random => new BitList(new BitArray(RedStarSoftLinq.FillArray(random.Next(200), _ => (byte)random.Next(256)))),
			random => new BitList(new BitArray(RedStarSoftLinq.FillArray(random.Next(1600), _ => random.Next(2) == 0))),
		};
		for (var i = 0; i < 10000; i++)
		{
			var a = funcs.Random(random)(random);
			var b = funcs2.Random(random2)(random2);
			if (b is G.IEnumerable<bool> bools)
				ProcessA(a, bools);
			if (b is G.IEnumerable<byte> bytes)
				ProcessA(a, bytes);
			if (b is G.IEnumerable<int> ints && (b.GetType().IsSZArray ? b.GetType().GetElementType() : b.GetType().GetGenericArguments()[0]) == typeof(int))
				ProcessA(a, ints);
			if (b is G.IEnumerable<uint> uints && (b.GetType().IsSZArray ? b.GetType().GetElementType() : b.GetType().GetGenericArguments()[0]) == typeof(uint))
				ProcessA(a, uints);
			if (b is BitArray bitArray)
			{
				var c = bitArray;
				Assert.AreEqual(E.SequenceEqual(E.OfType<bool>(c), a), a.Equals(c));
				c = new(E.ToArray(E.Append(E.OfType<bool>(bitArray), default!)));
				Assert.AreEqual(E.SequenceEqual(E.OfType<bool>(c), a), a.Equals(c));
				c = new(E.ToArray(E.Skip(E.OfType<bool>(bitArray), 1)));
				Assert.AreEqual(E.SequenceEqual(E.OfType<bool>(c), a), a.Equals(c));
				c = new(E.ToArray(E.Prepend(E.OfType<bool>(bitArray), default!)));
				Assert.AreEqual(E.SequenceEqual(E.OfType<bool>(c), a), a.Equals(c));
				c = new(E.ToArray(E.SkipLast(E.OfType<bool>(bitArray), 1)));
				Assert.AreEqual(E.SequenceEqual(E.OfType<bool>(c), a), a.Equals(c));
				c = new(E.ToArray(E.Append(E.SkipLast(E.OfType<bool>(bitArray), 1), default!)));
				Assert.AreEqual(E.SequenceEqual(E.OfType<bool>(c), a), a.Equals(c));
				c = new(E.ToArray(E.Prepend(E.Skip(E.OfType<bool>(bitArray), 1), default!)));
				Assert.AreEqual(E.SequenceEqual(E.OfType<bool>(c), a), a.Equals(c));
			}
		}
		void ProcessA<T>(BitList a, G.IEnumerable<T> b)
		{
			var c = b;
			ProcessB(a, c);
			c = E.Append(b, default!);
			ProcessB(a, c);
			c = E.Skip(b, 1);
			ProcessB(a, c);
			c = E.Prepend(b, default!);
			ProcessB(a, c);
			c = E.SkipLast(b, 1);
			ProcessB(a, c);
			c = E.Append(E.SkipLast(b, 1), default!);
			ProcessB(a, c);
			c = E.Prepend(E.Skip(b, 1), default!);
			ProcessB(a, c);
#pragma warning disable IDE0028 // Упростите инициализацию коллекции
#pragma warning disable IDE0301 // Упростите инициализацию коллекции
			c = new List<T>();
			Assert.AreEqual(a.Length == 0, a.Equals(c));
			c = Array.Empty<T>();
			Assert.AreEqual(a.Length == 0, a.Equals(c));
			c = new G.List<T>();
#pragma warning restore IDE0301 // Упростите инициализацию коллекции
#pragma warning restore IDE0028 // Упростите инициализацию коллекции
			Assert.AreEqual(a.Length == 0, a.Equals(c));
			c = new List<T>().Insert(0, default(T)!).GetSlice(1);
			Assert.AreEqual(a.Length == 0, a.Equals(c));
			c = E.Select(E.Take(b, 0), x => x);
			Assert.AreEqual(a.Length == 0, a.Equals(c));
			c = E.TakeWhile(b, _ => random3.Next(10) == -1);
			Assert.AreEqual(a.Length == 0, a.Equals(c));
		}
		void ProcessB<T>(BitList a, G.IEnumerable<T> b)
		{
			G.IEnumerable<T> c = RedStarSoftLinq.ToList(b);
			ProcessEquality(a, c);
			c = E.ToArray(b);
			ProcessEquality(a, c);
			c = E.ToList(b);
			ProcessEquality(a, c);
			c = new List<T>(b).Insert(0, default(T)!).GetSlice(1);
			ProcessEquality(a, c);
			c = E.Select(b, x => x);
			ProcessEquality(a, c);
			c = E.SkipWhile(b, _ => random3.Next(10) != -1);
			ProcessEquality(a, c);
		}
		static void ProcessEquality<T>(BitList a, G.IEnumerable<T> b)
		{
			if (b is G.IEnumerable<bool> bools)
			{
				var b2 = new BitList(bools);
				Assert.AreEqual(E.SequenceEqual(b2, a), a.Equals(b));
				if (b2.Length != 0)
					Assert.IsLessThanOrEqualTo(1, Abs(a.Length - b2.Length));
			}
			if (b is G.IEnumerable<byte> bytes)
			{
				var b2 = new BitList(bytes);
				Assert.AreEqual(E.SequenceEqual(b2.Take(a.Length), a), a.Equals(b));
				if (b2.Length != 0)
					Assert.IsLessThanOrEqualTo(1, Abs(GetArrayLength(a.Length, BitsPerByte) - GetArrayLength(b2.Length, BitsPerByte)));
			}
			if (b is G.IEnumerable<int> ints)
			{
				var b2 = new BitList(ints);
				Assert.AreEqual(E.SequenceEqual(b2.Take(a.Length), a), a.Equals(b));
				if (b2.Length != 0)
					Assert.IsLessThanOrEqualTo(1, Abs(GetArrayLength(a.Length, BitsPerInt) - GetArrayLength(b2.Length, BitsPerInt)));
			}
			if (b is G.IEnumerable<uint> uints)
			{
				var b2 = new BitList(uints);
				Assert.AreEqual(E.SequenceEqual(b2.Take(a.Length), a), a.Equals(b));
				if (b2.Length != 0)
					Assert.IsLessThanOrEqualTo(1, Abs(GetArrayLength(a.Length, BitsPerInt) - GetArrayLength(b2.Length, BitsPerInt)));
			}
		}
	}

	[TestMethod]
	public void TestFillInPlace()
	{
		var a = bitList.ToBitList();
		a.FillInPlace(true, 0);
		G.List<bool> b = [];
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a.FillInPlace(true, 3);
		b = [true, true, true];
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a.FillInPlace(true, 101);
		b = [.. E.Repeat(true, 101)];
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.FillInPlace(true, -1));
		a.FillInPlace(index => (index ^ index >> 1) % 2 == 1, 0);
		b = [];
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a.FillInPlace(index => (index ^ index >> 1) % 2 == 1, 3);
		b = [false, true, true];
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a.FillInPlace(index => (index ^ index >> 1) % 2 == 1, 101);
		b = [.. E.Select(E.Range(0, 101), index => (index ^ index >> 1) % 2 == 1)];
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.FillInPlace(index => (index ^ index >> 1) % 2 == 1, -1));
		a.FillInPlace(0, index => (index ^ index >> 1) % 2 == 1);
		b = [];
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a.FillInPlace(3, index => (index ^ index >> 1) % 2 == 1);
		b = [false, true, true];
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a.FillInPlace(101, index => (index ^ index >> 1) % 2 == 1);
		b = [.. E.Select(E.Range(0, 101), index => (index ^ index >> 1) % 2 == 1)];
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.FillInPlace(-1, index => (index ^ index >> 1) % 2 == 1));
	}

	[TestMethod]
	public void TestFilter()
	{
		var a = new BitList(bitList).Insert(3, shortBitList);
		var b = a.Filter(x => x ^ bitList[25]);
		var c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		var d = E.Where(c, x => x ^ bitList[25]);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.IsTrue(b.Equals(d));
		Assert.IsTrue(E.SequenceEqual(d, b));
		b = a.Filter((x, index) => index >= 11);
		d = E.Where(c, (x, index) => index >= 11);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.IsTrue(b.Equals(d));
		Assert.IsTrue(E.SequenceEqual(d, b));
	}

	[TestMethod]
	public void TestFilterInPlace()
	{
		var a = new BitList(bitList).Insert(3, shortBitList);
		var b = a.FilterInPlace(x => x ^ bitList[25]);
		var c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		c = E.ToList(E.Where(c, x => x ^ bitList[25]));
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a = new BitList(bitList).Insert(3, shortBitList);
		b = a.FilterInPlace((x, index) => index >= 11);
		c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		c = E.ToList(E.Where(c, (x, index) => index >= 11));
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
	}

	[TestMethod]
	public void TestFind()
	{
		var a = new BitList(bitList).Insert(3, shortBitList);
		var b = a.Find(x => !x ^ bitList[25]);
		var c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		var d = c.Find(x => !x ^ bitList[25]);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.AreEqual(d, b);
		a = new BitList(bitList).Insert(3, shortBitList);
		b = a.Find(x => x ^ x);
		c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		d = c.Find(x => x ^ x);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.AreEqual(d, b);
	}

	[TestMethod]
	public void TestFindAll()
	{
		var a = new BitList(bitList).Insert(3, shortBitList);
		var b = a.FindAll(x => !x ^ bitList[25]);
		var c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		var d = c.FindAll(x => !x ^ bitList[25]);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.IsTrue(b.Equals(d));
		Assert.IsTrue(E.SequenceEqual(d, b));
		a = new BitList(bitList).Insert(3, shortBitList);
		b = a.FindAll(x => !x);
		c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		d = c.FindAll(x => !x);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.IsTrue(b.Equals(d));
		Assert.IsTrue(E.SequenceEqual(d, b));
	}

	[TestMethod]
	public void TestFindIndex()
	{
		var a = new BitList(bitList).Insert(3, shortBitList);
		var b = a.FindIndex(x => !x ^ bitList[25]);
		var c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		var d = c.FindIndex(x => !x ^ bitList[25]);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.AreEqual(d, b);
		a = new BitList(bitList).Insert(3, shortBitList);
		b = a.FindIndex(x => x ^ x);
		c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		d = c.FindIndex(x => x ^ x);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.AreEqual(d, b);
	}

	[TestMethod]
	public void TestFindLast()
	{
		var a = new BitList(bitList).Insert(3, shortBitList);
		var b = a.FindLast(x => !x ^ bitList[25]);
		var c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		var d = c.FindLast(x => !x ^ bitList[25]);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.AreEqual(d, b);
		a = new BitList(bitList).Insert(3, shortBitList);
		b = a.FindLast(x => x ^ x);
		c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		d = c.FindLast(x => x ^ x);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.AreEqual(d, b);
	}

	[TestMethod]
	public void TestFindLastIndex()
	{
		var a = new BitList(bitList).Insert(3, shortBitList);
		var b = a.FindLastIndex(x => !x ^ bitList[25]);
		var c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		var d = c.FindLastIndex(x => !x ^ bitList[25]);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.AreEqual(d, b);
		a = new BitList(bitList).Insert(3, shortBitList);
		b = a.FindLastIndex(x => x ^ x);
		c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		d = c.FindLastIndex(x => x ^ x);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.AreEqual(d, b);
	}

	[TestMethod]
	public void TestGetAfter()
	{
		var a = new BitList(bitList);
		var b = a.GetAfter(new G.List<bool>() { false });
		var c = new G.List<bool>(a[1..]);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetAfter([]);
		c = new(bitList);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetAfter(new G.List<bool>() { true, true }, 65);
		c = [true, true, true, true];
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
	}

	[TestMethod]
	public void TestGetAfterLast()
	{
		var a = new BitList(bitList);
		var b = a.GetAfterLast(new G.List<bool>() { true }, 65);
		var c = new G.List<bool>(a[66..]);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetAfterLast([]);
		c = new(bitList);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetAfterLast(new G.List<bool>() { true, true }, 65);
		c = [true, true, true, true, true];
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
	}

	[TestMethod]
	public void TestGetBefore()
	{
		var a = new BitList(bitList);
		var b = a.GetBefore(new G.List<bool>() { true }, 65);
		var c = new G.List<bool>(a[..65]);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetBefore([]);
		c = [];
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetBefore(new G.List<bool>() { false, false }, 3, 2);
		c = [false, false, false];
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
	}

	[TestMethod]
	public void TestGetBeforeLast()
	{
		var a = new BitList(bitList);
		var b = a.GetBeforeLast(new G.List<bool>() { true }, 65);
		var c = new G.List<bool>(a[..65]);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetBeforeLast([]);
		c = [];
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetBeforeLast(new G.List<bool>() { false, false }, 3, 2);
		c = [false, false];
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
	}

	[TestMethod]
	public void TestGetBeforeSetAfter()
	{
		var a = new BitList(bitList);
		var b = a.GetBeforeSetAfter(new G.List<bool>() { true }, 65);
		var c = new G.List<bool>(bitList[..65]);
		var d = new G.List<bool>([true, true, true, true, true]);
		Assert.IsTrue(a.Equals(d));
		Assert.IsTrue(E.SequenceEqual(d, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
	}

	[TestMethod]
	public void TestGetBeforeSetAfterLast()
	{
		var a = new BitList(bitList);
		var b = a.GetBeforeSetAfterLast(new G.List<bool>() { true }, 65);
		var c = new G.List<bool>(bitList[..65]);
		var d = new G.List<bool>(bitList[66..]);
		Assert.IsTrue(a.Equals(d));
		Assert.IsTrue(E.SequenceEqual(d, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
	}

	[TestMethod]
	public void TestGetRange()
	{
		var a = new BitList(bitList);
		var b = a.GetRange(..);
		var c = new G.List<bool>(bitList);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetRange(.., true);
		b.Add(defaultBit);
		c = new G.List<bool>(bitList).GetRange(0, bitList.Length);
		c.Add(defaultBit);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetRange(..^1);
		c = new G.List<bool>(bitList).GetRange(0, bitList.Length - 1);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetRange(1..);
		c = new G.List<bool>(bitList).GetRange(1, bitList.Length - 1);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetRange(1..^1);
		c = new G.List<bool>(bitList).GetRange(1, bitList.Length - 2);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetRange(1..5);
		c = new G.List<bool>(bitList).GetRange(1, 4);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetRange(^5..);
		c = new G.List<bool>(bitList).GetRange(bitList.Length - 5, 5);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetRange(^5..^1);
		c = new G.List<bool>(bitList).GetRange(bitList.Length - 5, 4);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetRange(^50..50);
		c = new G.List<bool>(bitList).GetRange(bitList.Length - 50, 100 - bitList.Length);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => b = a.GetRange(-1..5));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => b = a.GetRange(^1..1));
		Assert.ThrowsExactly<ArgumentException>(() => b = a.GetRange(1..1000));
	}

	[TestMethod]
	public void TestGetSlice()
	{
		var a = new BitList(bitList);
		var b = a.GetSlice(..);
		var c = new G.List<bool>(bitList);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetSlice(1);
		c = new G.List<bool>(bitList).GetRange(1, bitList.Length - 1);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetSlice(1, 4);
		c = new G.List<bool>(bitList).GetRange(1, 4);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetSlice(^5);
		c = new G.List<bool>(bitList).GetRange(bitList.Length - 5, 5);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetSlice(..^1);
		c = new G.List<bool>(bitList).GetRange(0, bitList.Length - 1);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetSlice(1..);
		c = new G.List<bool>(bitList).GetRange(1, bitList.Length - 1);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetSlice(1..^1);
		c = new G.List<bool>(bitList).GetRange(1, bitList.Length - 2);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetSlice(1..5);
		c = new G.List<bool>(bitList).GetRange(1, 4);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetSlice(^5..);
		c = new G.List<bool>(bitList).GetRange(bitList.Length - 5, 5);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetSlice(^5..^1);
		c = new G.List<bool>(bitList).GetRange(bitList.Length - 5, 4);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.GetSlice(^50..50);
		c = new G.List<bool>(bitList).GetRange(bitList.Length - 50, 100 - bitList.Length);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => b = a.GetSlice(-1..5));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => b = a.GetSlice(^1..1));
		Assert.ThrowsExactly<ArgumentException>(() => b = a.GetSlice(1..1000));
	}

	[TestMethod]
	public void TestGetSmallRange()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		byte[] bytes;
		BitList bitList;
		G.List<bool> bitList2;
		int length;
		int sourceIndex;
		uint range;
		for (var i = 0; i < 1000; i++)
		{
			bytes = new byte[40];
			random.NextBytes(bytes);
			length = random.Next(33);
			sourceIndex = random.Next(bytes.Length * BitsPerByte - length);
			bitList = new(bytes);
			bitList2 = new(bitList);
			range = bitList.GetSmallRange(sourceIndex, length);
			Assert.IsTrue(new BitList([range])[..length].Equals(bitList[sourceIndex..(sourceIndex + length)]));
			Assert.IsTrue(new BitList([range])[..length].Equals(bitList2.GetRange(sourceIndex, length)));
			Assert.IsTrue(E.SequenceEqual(bitList2.GetRange(sourceIndex, length), new BitList([range])[..length]));
		}
		length = 32;
		for (var i = 0; i < 100; i++)
		{
			bytes = new byte[40];
			random.NextBytes(bytes);
			sourceIndex = random.Next(bytes.Length * BitsPerByte - length);
			bitList = new(bytes);
			bitList2 = new(bitList);
			range = bitList.GetSmallRange(sourceIndex, length);
			Assert.IsTrue(new BitList([range])[..length].Equals(bitList[sourceIndex..(sourceIndex + length)]));
			Assert.IsTrue(new BitList([range])[..length].Equals(bitList2.GetRange(sourceIndex, length)));
			Assert.IsTrue(E.SequenceEqual(bitList2.GetRange(sourceIndex, length), new BitList([range])[..length]));
		}
	}

	[TestMethod]
	public void TestIndexOf()
	{
		var a = new BitList(bitList2);
		var b = a.IndexOf(false);
		Assert.AreEqual(0, b);
		b = a.IndexOf(false, 65);
		Assert.AreEqual(134, b);
		b = a.IndexOf(false, 65, 32);
		Assert.AreEqual(-1, b);
		b = a.IndexOf(a[1], 1, 2);
		Assert.AreEqual(1, b);
		b = a.IndexOf(new G.List<bool>() { false, false, false });
		Assert.AreEqual(0, b);
		b = a.IndexOf(new G.List<bool>() { false, true, false }, 65);
		Assert.AreEqual(-1, b);
		b = a.IndexOf(new[] { a[4], a[5], a[6], a[7], a[8] }, 4);
		Assert.AreEqual(4, b);
		b = a.IndexOf(new[] { a[4], a[5], a[6], a[7], a[8] }, 0, 4);
		Assert.AreEqual(-1, b);
		Assert.ThrowsExactly<ArgumentNullException>(() => a.IndexOf((G.IEnumerable<bool>)null!));
	}

	[TestMethod]
	public void TestIndexOfAny()
	{
		var a = new BitList(bitList);
		var b = a.IndexOfAny(new G.List<bool>() { false, true, true });
		Assert.AreEqual(0, b);
		b = a.IndexOfAny(new G.List<bool>() { a[9], a[2], a[45] }, 2);
		Assert.AreEqual(2, b);
		b = a.IndexOfAny(new G.List<bool>() { true, true, true }, 0, 4);
		Assert.AreEqual(-1, b);
		b = a.IndexOfAny(new G.List<bool>() { false, false, false }, 65);
		Assert.AreEqual(-1, b);
		Assert.ThrowsExactly<ArgumentNullException>(() => a.IndexOfAny((G.IEnumerable<bool>)null!));
	}

	[TestMethod]
	public void TestIndexOfAnyExcluding()
	{
		var a = new BitList(bitList);
		var b = a.IndexOfAnyExcluding(new G.List<bool>() { false, true, true });
		Assert.AreEqual(-1, b);
		b = a.IndexOfAnyExcluding(new G.List<bool>() { false, false, false }, 65);
		Assert.AreEqual(65, b);
		b = a.IndexOfAnyExcluding(a);
		Assert.AreEqual(-1, b);
		Assert.ThrowsExactly<ArgumentNullException>(() => a.IndexOfAnyExcluding((G.IEnumerable<bool>)null!));
	}

	[TestMethod]
	public void TestLastIndexOf()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		for (var i = 0; i < 100000; i++)
		{
			BitList a = new(RedStarSoftLinq.Fill(3, _ => random.Next(10) switch
				{
					0 => 0u,
					1 => 4294967295,
					_ => (uint)random.Next() | (uint)random.Next(2) * 2147483648,
				}));
			var b = E.ToList(a);
			Assert.AreEqual(a.LastIndexOf(false), b.LastIndexOf(false));
			Assert.AreEqual(a.LastIndexOf(true), b.LastIndexOf(true));
		}
		{
			var a = new BitList(bitList);
			var b = a.LastIndexOf(new[] { a[1], a[2] }, 2);
			Assert.AreEqual(1, b);
			b = a.LastIndexOf(new BitList(5, true), 3, 2);
			Assert.AreEqual(-1, b);
			b = a.LastIndexOf(new G.List<bool>() { false, true, true });
			Assert.AreEqual(63, b);
			b = a.LastIndexOf(new G.List<bool>() { false, true, false });
			Assert.AreEqual(54, b);
			b = a.LastIndexOf(new[] { a[4], a[5], a[6], a[7], a[8] }, 3);
			Assert.AreEqual(-1, b);
			b = a.LastIndexOf(new[] { a[4], a[5], a[6], a[7], a[8] });
			Assert.AreEqual(56, b);
			Assert.ThrowsExactly<ArgumentNullException>(() => a.LastIndexOf((G.IEnumerable<bool>)null!));
		}
	}

	[TestMethod]
	public void TestLastIndexOfAny()
	{
		var a = new BitList(bitList);
		var b = a.LastIndexOfAny(new G.List<bool>() { false, true, true });
		Assert.AreEqual(70, b);
		b = a.LastIndexOfAny(new G.List<bool>() { a[9], a[2], a[45] }, 9);
		Assert.AreEqual(9, b);
		b = a.LastIndexOfAny(new BitList(3, true), 4);
		Assert.AreEqual(-1, b);
		b = a.LastIndexOfAny(new G.List<bool>() { true, true, true }, 3);
		Assert.AreEqual(-1, b);
		Assert.ThrowsExactly<ArgumentNullException>(() => a.LastIndexOfAny((G.IEnumerable<bool>)null!));
	}

	[TestMethod]
	public void TestLastIndexOfAnyExcluding()
	{
		var a = new BitList(bitList);
		var b = a.LastIndexOfAnyExcluding(new G.List<bool>() { false, true, true });
		Assert.AreEqual(-1, b);
		b = a.LastIndexOfAnyExcluding(new G.List<bool>() { true, true, true }, 3);
		Assert.AreEqual(3, b);
		b = a.LastIndexOfAnyExcluding(a);
		Assert.AreEqual(-1, b);
		Assert.ThrowsExactly<ArgumentNullException>(() => a.LastIndexOfAnyExcluding((G.IEnumerable<bool>)null!));
	}

	[TestMethod]
	public void TestNot()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		for (var i = 0; i < 10000; i++)
		{
			BitArray leftArray = new(RedStarSoftLinq.FillArray(random.Next(0, 200), _ => (byte)random.Next(256)));
			BitList leftList = new(leftArray);
			leftArray.Not();
			leftList.Not();
			Assert.IsTrue(RedStarSoftLinq.Equals(leftList, E.OfType<bool>(leftArray)));
			Assert.IsTrue(E.SequenceEqual(E.OfType<bool>(leftArray), leftList));
		}
	}

	[TestMethod]
	public void TestOr()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		for (var i = 0; i < 10000; i++)
		{
			BitArray leftArray = new(RedStarSoftLinq.FillArray(random.Next(0, 200), _ => (byte)random.Next(256)));
			BitArray rightArray = new(RedStarSoftLinq.FillArray(random.Next(0, 200), _ => (byte)random.Next(256)));
			rightArray.Length = leftArray.Length;
			BitList leftList = new(leftArray);
			BitList rightList = new(rightArray);
			leftArray.Or(rightArray);
			leftList.Or(rightList);
			Assert.IsTrue(RedStarSoftLinq.Equals(leftList, E.OfType<bool>(leftArray)));
			Assert.IsTrue(E.SequenceEqual(E.OfType<bool>(leftArray), leftList));
			Assert.IsTrue(RedStarSoftLinq.Equals(rightList, E.OfType<bool>(rightArray)));
			Assert.IsTrue(E.SequenceEqual(E.OfType<bool>(rightArray), rightList));
		}
	}

	[TestMethod]
	public void TestPad()
	{
		var a = new BitList(bitList);
		var b = a.Pad(100);
		var c = new G.List<bool>(bitList);
		c.InsertRange(0, new BitList(14, false));
		c.AddRange(new BitList(15, false));
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.Pad(100, true);
		c = new G.List<bool>(bitList);
		c.InsertRange(0, new BitList(14, true));
		c.AddRange(new BitList(15, true));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.Pad(36);
		c = new G.List<bool>(bitList);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.Pad(36, true);
		c = new G.List<bool>(bitList);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.Pad(-1));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.Pad(-1, true));
	}

	[TestMethod]
	public void TestPadInPlace()
	{
		var a = new BitList(bitList);
		var b = a.PadInPlace(100);
		var c = new G.List<bool>(bitList);
		c.InsertRange(0, new BitList(14, false));
		c.AddRange(new BitList(15, false));
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new(bitList);
		b = a.PadInPlace(100, true);
		c = new G.List<bool>(bitList);
		c.InsertRange(0, new BitList(14, true));
		c.AddRange(new BitList(15, true));
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new(bitList);
		b = a.PadInPlace(36);
		c = new G.List<bool>(bitList);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new(bitList);
		b = a.PadInPlace(36, true);
		c = new G.List<bool>(bitList);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.PadInPlace(-1));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.PadInPlace(-1, true));
	}

	[TestMethod]
	public void TestPadLeft()
	{
		var a = new BitList(bitList);
		var b = a.PadLeft(100);
		var c = new G.List<bool>(bitList);
		c.InsertRange(0, new BitList(29, false));
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.PadLeft(100, true);
		c = new G.List<bool>(bitList);
		c.InsertRange(0, new BitList(29, true));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.PadLeft(36);
		c = new G.List<bool>(bitList);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.PadLeft(36, true);
		c = new G.List<bool>(bitList);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.PadLeft(-1));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.PadLeft(-1, true));
	}

	[TestMethod]
	public void TestPadLeftInPlace()
	{
		var a = new BitList(bitList);
		var b = a.PadLeftInPlace(100);
		var c = new G.List<bool>(bitList);
		c.InsertRange(0, new BitList(29, false));
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new(bitList);
		b = a.PadLeftInPlace(100, true);
		c = new G.List<bool>(bitList);
		c.InsertRange(0, new BitList(29, true));
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new(bitList);
		b = a.PadLeftInPlace(36);
		c = new G.List<bool>(bitList);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new(bitList);
		b = a.PadLeftInPlace(36, true);
		c = new G.List<bool>(bitList);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.PadLeftInPlace(-1));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.PadLeftInPlace(-1, true));
	}

	[TestMethod]
	public void TestPadRight()
	{
		var a = new BitList(bitList);
		var b = a.PadRight(100);
		var c = new G.List<bool>(bitList);
		c.AddRange(new BitList(29, false));
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.PadRight(100, true);
		c = new G.List<bool>(bitList);
		c.AddRange(new BitList(29, true));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.PadRight(36);
		c = new G.List<bool>(bitList);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = a.PadRight(36, true);
		c = new G.List<bool>(bitList);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.PadRight(-1));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.PadRight(-1, true));
	}

	[TestMethod]
	public void TestPadRightInPlace()
	{
		var a = new BitList(bitList);
		var b = a.PadRightInPlace(100);
		var c = new G.List<bool>(bitList);
		c.AddRange(new BitList(29, false));
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new(bitList);
		b = a.PadRightInPlace(100, true);
		c = new G.List<bool>(bitList);
		c.AddRange(new BitList(29, true));
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new(bitList);
		b = a.PadRightInPlace(36);
		c = new G.List<bool>(bitList);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new(bitList);
		b = a.PadRightInPlace(36, true);
		c = new G.List<bool>(bitList);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.PadRightInPlace(-1));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a.PadRightInPlace(-1, true));
	}

	[TestMethod]
	public void TestRemove()
	{
		var a = new BitList(bitList);
		var b = new BitList(a).RemoveEnd(70);
		var c = new G.List<bool>(bitList);
		c.RemoveRange(70, 1);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = new BitList(a).Remove(0, 1);
		c = new G.List<bool>(bitList);
		c.RemoveRange(0, 1);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = new BitList(a).Remove(1, bitList.Length - 2);
		c = new G.List<bool>(bitList);
		c.RemoveRange(1, bitList.Length - 2);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = new BitList(a).Remove(1, 4);
		c = new G.List<bool>(bitList);
		c.RemoveRange(1, 4);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = new BitList(a).Remove(bitList.Length - 5, 4);
		c = new G.List<bool>(bitList);
		c.RemoveRange(bitList.Length - 5, 4);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = new BitList(a).Remove(bitList.Length - 50, 100 - bitList.Length);
		c = new G.List<bool>(bitList);
		c.RemoveRange(bitList.Length - 50, 100 - bitList.Length);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => b = new BitList(a).Remove(-1, 6));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => b = new BitList(a).Remove(bitList.Length - 1, 2 - bitList.Length));
		Assert.ThrowsExactly<ArgumentException>(() => b = new BitList(a).Remove(1, 1000));
		b = new BitList(a).Remove(..);
		c = [];
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = new BitList(a).Remove(..^1);
		c = new G.List<bool>(bitList);
		c.RemoveRange(0, bitList.Length - 1);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = new BitList(a).Remove(1..);
		c = new G.List<bool>(bitList);
		c.RemoveRange(1, bitList.Length - 1);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = new BitList(a).Remove(1..^1);
		c = new G.List<bool>(bitList);
		c.RemoveRange(1, bitList.Length - 2);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = new BitList(a).Remove(1..5);
		c = new G.List<bool>(bitList);
		c.RemoveRange(1, 4);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = new BitList(a).Remove(^5..^1);
		c = new G.List<bool>(bitList);
		c.RemoveRange(bitList.Length - 5, 4);
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		b = new BitList(a).Remove(^50..50);
		c = new G.List<bool>(bitList);
		c.RemoveRange(bitList.Length - 50, 100 - bitList.Length);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => b = new BitList(a).Remove(-1..5));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => b = new BitList(a).Remove(^1..1));
		Assert.ThrowsExactly<ArgumentException>(() => b = new BitList(a).Remove(1..1000));
	}

	[TestMethod]
	public void TestRemoveAll()
	{
		var a = new BitList(bitList).Insert(3, shortBitList);
		var b = a.RemoveAll(x => !x ^ bitList[25]);
		var c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		var d = c.RemoveAll(x => !x ^ bitList[25]);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.AreEqual(d, b);
		a = new BitList(bitList).Insert(3, shortBitList);
		b = a.RemoveAll(x => x);
		c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		d = c.RemoveAll(x => x);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.AreEqual(d, b);
	}

	[TestMethod]
	public void TestRemoveAt()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		var a = new BitList(bitList);
		for (var i = 0; i < 1000; i++)
		{
			var index = random.Next(a.Length);
			var b = new BitList(a).RemoveAt(index);
			var c = new G.List<bool>(a);
			c.RemoveAt(index);
			Assert.IsTrue(a[..index].Equals(b[..index]));
			Assert.IsTrue(E.SequenceEqual(b[..index], a[..index]));
			Assert.IsTrue(a[(index + 1)..].Equals(b[index..]));
			Assert.IsTrue(E.SequenceEqual(b[index..], a[(index + 1)..]));
			Assert.IsTrue(b.Equals(c));
			Assert.IsTrue(E.SequenceEqual(c, b));
		}
	}

	[TestMethod]
	public void TestRemoveValue()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		for (var i = 0; i < 1000; i++)
		{
			var a = new Chain(15, 10).ToBitList();
			var value = a.Random(random);
			var b = new BitList(a);
			b.RemoveValue(value);
			var c = new G.List<bool>(a);
			c.Remove(value);
			Assert.IsTrue(b.Equals(c));
			Assert.IsTrue(E.SequenceEqual(c, b));
		}
	}

	[TestMethod]
	public void TestRepeat()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		for (var i = 0; i < 1000; i++)
		{
			var arr = RedStarSoftLinq.FillArray(random.Next(1, 101), _ => random.Next());
			var a = arr.ToBitList();
			var b = E.ToList(E.SelectMany(arr, x => E.Select(E.Range(0, 32), y => (x & 1 << y) != 0)));
			Assert.IsTrue(a.Equals(b));
			Assert.IsTrue(E.SequenceEqual(b, a));
			var n = random.Next(11);
			var c = a.Repeat(n);
			var d = new G.List<bool>();
			for (var j = 0; j < n; j++)
				d.AddRange(b);
			Assert.IsTrue(c.Equals(d));
			Assert.IsTrue(E.SequenceEqual(d, c));
		}
	}

	[TestMethod]
	public void TestReplace()
	{
		var a = new BitList(bitList).Replace(defaultBitCollection);
		var b = new G.List<bool>(bitList);
		b.Clear();
		b.AddRange(defaultBitCollection);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a = new BitList(bitList).AddRange(E.Take(defaultBitCollection, 2..5));
		b = new G.List<bool>(bitList);
		b.AddRange(E.Take(E.Skip(defaultBitCollection, 2), 3));
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
	}

	[TestMethod]
	public void TestReplaceRange()
	{
		var a = new BitList(bitList).ReplaceRange(2, 3, defaultBitCollection);
		var b = new G.List<bool>(bitList);
		b.RemoveRange(2, 3);
		b.InsertRange(2, defaultBitCollection);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a = new BitList(bitList).Insert(2, E.Take(defaultBitCollection, 2..5));
		b = new G.List<bool>(bitList);
		b.InsertRange(2, E.Take(E.Skip(defaultBitCollection, 2), 3));
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.ThrowsExactly<ArgumentException>(() => a = new BitList(bitList).ReplaceRange(1, 1000, new[] { defaultBit }));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BitList(bitList).ReplaceRange(-1, 3, defaultBitCollection));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BitList(bitList).ReplaceRange(4, -2, defaultBitCollection));
		Assert.ThrowsExactly<ArgumentNullException>(() => new BitList(bitList).ReplaceRange(4, 1, null!));
	}

	[TestMethod]
	public void TestReverse()
	{
		var a = new BitList(bitList).Reverse();
		var b = new G.List<bool>(bitList);
		b.Reverse();
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a = new BitList(bitList).AddRange(E.Take(defaultBitCollection, 2..5)).Reverse();
		b = new G.List<bool>(bitList);
		b.AddRange(E.Take(E.Skip(defaultBitCollection, 2), 3));
		b.Reverse();
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a = new BitList(bitList).AddRange(E.Take(defaultBitCollection, 2..5)).Reverse(2, 4);
		b = new G.List<bool>(bitList);
		b.AddRange(E.Take(E.Skip(defaultBitCollection, 2), 3));
		b.Reverse(2, 4);
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
	}

	[TestMethod]
	public void TestSetAll()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		var bytes = new byte[40];
		BitList bitList;
		G.List<bool> boolList;
		int count;
		int index;
		bool value;
		int endIndex;
		for (var i = 0; i < 1000; i++)
		{
			random.NextBytes(bytes);
			count = random.Next(97);
			index = random.Next(bytes.Length * BitsPerByte - count + 1);
			value = random.Next(2) == 0;
			bitList = new(bytes);
			boolList = new(bitList);
			bitList.SetAll(value, index, count);
			endIndex = index + count;
			for (var j = index; j < endIndex; j++)
				boolList[j] = value;
			Assert.IsTrue(bitList.Equals(boolList));
			Assert.IsTrue(E.SequenceEqual(boolList, bitList));
		}
	}

	[TestMethod]
	public void TestSetOrAdd()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		var a = new BitList(bitList);
		var b = new G.List<bool>(bitList);
		for (var i = 0; i < 1000; i++)
		{
			var index = (int)Floor(Cbrt(random.NextDouble()) * (a.Length + 1));
			var n = random.Next(2) == 0;
			a.SetOrAdd(index, n);
			if (index < b.Count)
				b[index] = n;
			else
				b.Add(n);
			Assert.IsTrue(a.Equals(b));
			Assert.IsTrue(E.SequenceEqual(b, a));
		}
	}

	[TestMethod]
	public void TestSetRange()
	{
		var a = new BitList(bitList).SetRange(2, defaultBitCollection);
		var newList = E.ToList(defaultBitCollection);
		var b = new G.List<bool>(bitList);
		for (var i = 0; i < newList.Count; i++)
			b[i + 2] = newList[i];
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a = new BitList(bitList).SetRange(7, defaultByteCollection);
		var newList2 = E.ToList(E.SelectMany(defaultByteCollection, x => E.Select(E.Range(0, BitsPerByte), y => (x & 1 << y) != 0)));
		b = new G.List<bool>(bitList);
		for (var i = 0; i < newList2.Count; i++)
			b[i + 7] = newList2[i];
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		a = new BitList(bitList).SetRange(5, defaultIntCollection);
		var newList3 = E.ToList(E.SelectMany(defaultIntCollection, x => E.Select(E.Range(0, BitsPerInt), y => (x & 1 << y) != 0)));
		b = new G.List<bool>(bitList);
		for (var i = 0; i < newList3.Count; i++)
			b[i + 5] = newList3[i];
		a = new BitList(bitList).SetRange(4, defaultUIntCollection);
		var newList4 = E.ToList(E.SelectMany(defaultUIntCollection, x => E.Select(E.Range(0, BitsPerInt), y => (x & 1 << y) != 0)));
		b = new G.List<bool>(bitList);
		for (var i = 0; i < newList4.Count; i++)
			b[i + 4] = newList4[i];
		Assert.IsTrue(a.Equals(b));
		Assert.IsTrue(E.SequenceEqual(b, a));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BitList(bitList).SetRange(-1, newList));
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BitList(bitList).SetRange(1000, newList));
		Assert.ThrowsExactly<ArgumentNullException>(() => new BitList(bitList).SetRange(4, (BitArray)null!));
		Assert.ThrowsExactly<ArgumentNullException>(() => new BitList(bitList).SetRange(4, (G.IEnumerable<byte>)null!));
		Assert.ThrowsExactly<ArgumentNullException>(() => new BitList(bitList).SetRange(4, (G.IEnumerable<bool>)null!));
		Assert.ThrowsExactly<ArgumentNullException>(() => new BitList(bitList).SetRange(4, (G.IEnumerable<int>)null!));
		Assert.ThrowsExactly<ArgumentNullException>(() => new BitList(bitList).SetRange(4, (G.IEnumerable<uint>)null!));
	}

	[TestMethod]
	public void TestSkip()
	{
		var a = new BitList(bitList);
		var b = a.Skip(2);
		var c = E.Skip(new G.List<bool>(bitList), 2);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new BitList(bitList);
		b = a.Skip(0);
		c = E.Skip(new G.List<bool>(bitList), 0);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new BitList(bitList);
		b = a.Skip(1000);
		c = E.Skip(new G.List<bool>(bitList), 1000);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new BitList(bitList);
		b = a.Skip(-4);
		c = E.Skip(new G.List<bool>(bitList), -4);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
	}

	[TestMethod]
	public void TestSkipLast()
	{
		var a = new BitList(bitList);
		var b = a.SkipLast(2);
		var c = E.SkipLast(new G.List<bool>(bitList), 2);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new BitList(bitList);
		b = a.SkipLast(0);
		c = E.SkipLast(new G.List<bool>(bitList), 0);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new BitList(bitList);
		b = a.SkipLast(1000);
		c = E.SkipLast(new G.List<bool>(bitList), 1000);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new BitList(bitList);
		b = a.SkipLast(-4);
		c = E.SkipLast(new G.List<bool>(bitList), -4);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
	}

	[TestMethod]
	public void TestSkipWhile()
	{
		var a = new BitList(bitList).Insert(3, shortBitList);
		var b = a.SkipWhile(x => x ^ bitList[25]);
		var c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		var d = E.ToList(E.SkipWhile(c, x => x ^ bitList[25]));
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.IsTrue(b.Equals(d));
		Assert.IsTrue(E.SequenceEqual(d, b));
		a = new BitList(bitList).Insert(3, shortBitList);
		b = a.SkipWhile((x, index) => !x || index < 1);
		c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		d = E.ToList(E.SkipWhile(E.Skip(c, 1), (x, index) => !x || index < 1));
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.IsTrue(b.Equals(d));
		Assert.IsTrue(E.SequenceEqual(d, b));
	}

	[TestMethod]
	public void TestStartsWith()
	{
		var a = new BitList(bitList);
		var b = a.StartsWith(new G.List<bool>() { false });
		Assert.IsTrue(b);
		b = a.StartsWith(new G.List<bool>() { false, false, false, false, false });
		Assert.IsTrue(b);
		b = a.StartsWith(new G.List<bool>() { false, false, false, false, true });
		Assert.IsFalse(b);
		Assert.ThrowsExactly<ArgumentNullException>(() => a.StartsWith((G.IEnumerable<bool>)null!));
	}

	[TestMethod]
	public void TestTake()
	{
		var a = new BitList(bitList);
		var b = a.Take(2);
		var c = E.Take(new G.List<bool>(bitList), 2);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new BitList(bitList);
		b = a.Take(0);
		c = E.Take(new G.List<bool>(bitList), 0);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new BitList(bitList);
		b = a.Take(1000);
		c = E.Take(new G.List<bool>(bitList), 1000);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new BitList(bitList);
		b = a.Take(-4);
		c = E.Take(new G.List<bool>(bitList), -4);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
	}

	[TestMethod]
	public void TestTakeLast()
	{
		var a = new BitList(bitList);
		var b = a.TakeLast(2);
		var c = E.TakeLast(new G.List<bool>(bitList), 2);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new BitList(bitList);
		b = a.TakeLast(0);
		c = E.TakeLast(new G.List<bool>(bitList), 0);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new BitList(bitList);
		b = a.TakeLast(1000);
		c = E.TakeLast(new G.List<bool>(bitList), 1000);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
		a = new BitList(bitList);
		b = a.TakeLast(-4);
		c = E.TakeLast(new G.List<bool>(bitList), -4);
		Assert.IsTrue(a.Equals(bitList));
		Assert.IsTrue(E.SequenceEqual(bitList, a));
		Assert.IsTrue(b.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, b));
	}

	[TestMethod]
	public void TestTakeWhile()
	{
		var a = new BitList(bitList).Insert(3, shortBitList);
		var b = a.TakeWhile(x => x ^ bitList[25]);
		var c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		var d = E.ToList(E.TakeWhile(c, x => x ^ bitList[25]));
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.IsTrue(b.Equals(d));
		Assert.IsTrue(E.SequenceEqual(d, b));
		a = new BitList(bitList).Insert(3, shortBitList);
		b = a.TakeWhile((x, index) => index < 10);
		c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		d = E.ToList(E.TakeWhile(E.Take(c, 10), (x, index) => index < 10));
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.IsTrue(b.Equals(d));
		Assert.IsTrue(E.SequenceEqual(d, b));
	}

	[TestMethod]
	public void TestToArray()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		BaseListTests<bool, BitList>.TestToArray(() => random.Next(2) == 0);
	}

	[TestMethod]
	public void TestTrimExcess()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		BaseListTests<bool, BitList>.TestTrimExcess(() => random.Next(2) == 0);
	}

	[TestMethod]
	public void TestTrueForAll()
	{
		var a = new BitList(bitList).Insert(3, shortBitList);
		var b = a.TrueForAll(x => x ^ bitList[25]);
		var c = new G.List<bool>(bitList);
		c.InsertRange(3, shortBitList);
		var d = c.TrueForAll(x => x ^ bitList[25]);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.AreEqual(d, b);
		b = a.TrueForAll(x => x ^ !x);
		d = c.TrueForAll(x => x ^ !x);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.AreEqual(d, b);
		b = a.TrueForAll(x => x ^ x);
		d = c.TrueForAll(x => x ^ x);
		Assert.IsTrue(a.Equals(c));
		Assert.IsTrue(E.SequenceEqual(c, a));
		Assert.AreEqual(d, b);
	}

	[TestMethod]
	public void TestXor()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		for (var i = 0; i < 10000; i++)
		{
			BitArray leftArray = new(RedStarSoftLinq.FillArray(random.Next(0, 200), _ => (byte)random.Next(256)));
			BitArray rightArray = new(RedStarSoftLinq.FillArray(random.Next(0, 200), _ => (byte)random.Next(256)));
			rightArray.Length = leftArray.Length;
			BitList leftList = new(leftArray);
			BitList rightList = new(rightArray);
			leftArray.Xor(rightArray);
			leftList.Xor(rightList);
			Assert.IsTrue(RedStarSoftLinq.Equals(leftList, E.OfType<bool>(leftArray)));
			Assert.IsTrue(E.SequenceEqual(E.OfType<bool>(leftArray), leftList));
			Assert.IsTrue(RedStarSoftLinq.Equals(rightList, E.OfType<bool>(rightArray)));
			Assert.IsTrue(E.SequenceEqual(E.OfType<bool>(rightArray), rightList));
		}
	}
}
