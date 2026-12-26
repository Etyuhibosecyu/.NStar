namespace RedStarMath;
#pragma warning disable CA2260 // Используйте правильный параметр типа
public readonly struct LongComplex(LongReal real, LongReal imaginary) : IComplexNumber<LongReal, LongComplex>, IMpzTEquatable
#pragma warning restore CA2260 // Используйте правильный параметр типа
{
	public LongComplex(decimal op, int mantissaLength = LongReal.DefaultMantissaLength) : this(op.ToReal(), mantissaLength) { }

	public LongComplex(double op, int mantissaLength = LongReal.MinMantissaLength)
		: this(new LongReal(op, mantissaLength), new LongReal(0d, mantissaLength)) { }

	public LongComplex(int op, int mantissaLength = LongReal.MinMantissaLength) : this(new MpzT(op), mantissaLength) { }

	public LongComplex(uint op, int mantissaLength = LongReal.MinMantissaLength) : this(new MpzT(op), mantissaLength) { }

	public LongComplex(long op, int mantissaLength = LongReal.MinMantissaLength) : this(new MpzT(op), mantissaLength) { }

	public LongComplex(ulong op, int mantissaLength = LongReal.MinMantissaLength) : this(new MpzT(op), mantissaLength) { }

	public LongComplex(MpzT op, int mantissaLength = LongReal.DefaultMantissaLength)
		: this(new LongReal(op), mantissaLength) { }

	public LongComplex(MpuT op, int mantissaLength = LongReal.DefaultMantissaLength)
		: this(new LongReal(op), mantissaLength) { }

	public LongComplex(UnsignedLongReal op, int mantissaLength = LongReal.AutoMantissaLength)
		: this(new LongReal(op), mantissaLength) { }

	public LongComplex(LongReal op, int mantissaLength = LongReal.AutoMantissaLength)
		: this(new LongReal(op, mantissaLength), new LongReal(0d, mantissaLength)) { }

	public LongComplex(Complex op, int mantissaLength = LongReal.MinMantissaLength)
		: this(new LongReal(op.Real, mantissaLength), new LongReal(op.Imaginary, mantissaLength)) { }

	public LongComplex(LongComplex op, int mantissaLength = LongReal.AutoMantissaLength)
		: this(new LongReal(op.Real, mantissaLength), new LongReal(op.Imaginary, mantissaLength)) { }

	public LongComplex(ReadOnlySpan<byte> bytes, int order) : this(bytes.Length < sizeof(int)
#pragma warning disable IDE0079 // Удалить ненужное подавление
#pragma warning disable S1121
		|| BitConverter.ToInt32(bytes) is var realLength && (bytes = bytes[sizeof(int)..]).Length < realLength
#pragma warning restore S1121
#pragma warning restore IDE0079 // Удалить ненужное подавление
		? throw new ArgumentException(TooShort)
		: new LongReal(bytes[..realLength], order), new LongReal(bytes[realLength..], order))
	{
	}

	public static LongComplex AdditiveIdentity => Zero;
	static Func<LongReal, LongReal, LongComplex> IComplexNumber<LongReal, LongComplex>.Creator =>
		(real, imaginary) => new(real, imaginary);
	/// <inheritdoc cref="IFloatingPointConstants{double}.E"/>
	public static LongComplex E => new(LongReal.E, LongReal.Zero);
	public LongReal Imaginary { get; } = imaginary;
	public LongReal Magnitude => ((IComplexNumber<LongReal, LongComplex>)this).MagnitudeInterface;
	public static LongComplex MultiplicativeIdentity => One;
	/// <inheritdoc cref="LongReal.NaN"/>
	public static LongComplex NaN { get; } = new(LongReal.NaN, LongReal.Zero);
	/// <inheritdoc cref="LongReal.NegativeInfinity"/>
	public static LongComplex NegativeInfinity { get; } = new(LongReal.NegativeInfinity, LongReal.Zero);
	/// <inheritdoc cref="ISignedNumber{double}.NegativeOne"/>
	public static LongComplex NegativeOne => new(LongReal.NegativeOne, LongReal.Zero);
	public static LongComplex One => new(LongReal.One, LongReal.Zero);
	public LongReal Phase => ((IComplexNumber<LongReal, LongComplex>)this).PhaseInterface;
	/// <inheritdoc cref="IFloatingPointConstants{double}.Pi"/>
	public static LongComplex Pi => new(LongReal.Pi, LongReal.Zero);
	/// <inheritdoc cref="LongReal.PositiveInfinity"/>
	public static LongComplex PositiveInfinity { get; } = new(LongReal.PositiveInfinity, LongReal.Zero);
	public static int Radix => 2;
	public LongReal Real { get; } = real;
	/// <inheritdoc cref="IFloatingPointConstants{double}.Tau"/>
	public static LongComplex Tau => new(LongReal.Tau, LongReal.Zero);
	public static LongComplex Zero => new(LongReal.Zero, LongReal.Zero);

	/// <summary>
	/// Computes the absolute of this number.
	/// </summary>
	/// <returns>The absolute of this number.</returns>
	public LongReal Abs() => IComplexNumber<LongReal, LongComplex>.AbsInterface(this);
	/// <inheritdoc cref="INumberBase{Complex}.Abs"/>
	public static LongReal Abs(LongComplex value) => IComplexNumber<LongReal, LongComplex>.AbsInterface(value);
	static LongComplex INumberBase<LongComplex>.Abs(LongComplex value) =>
		IComplexNumber<LongReal, LongComplex>.AbsInterface(value);

	/// <summary>
	/// Вычисляет арккосинус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - Pi &gt;&gt; 1;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше 1 - неопределенность;<br />
	/// в остальных случаях - арккосинус данного числа.
	/// </returns>
	public LongComplex Acos() => IComplexNumber<LongReal, LongComplex>.AcosInterface(this);

	/// <summary>
	/// Вычисляет арккосинус указанного числа.
	/// </summary>
	/// <param name="value">Число, являющееся аргументом данной функции
	/// (эта функция статическая и зависит только от аргумента).</param>
	/// <returns>
	/// Для нуля - Pi &gt;&gt; 1;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше 1 - неопределенность;<br />
	/// в остальных случаях - арккосинус данного числа.
	/// </returns>
	public static LongComplex Acos(LongComplex value) => IComplexNumber<LongReal, LongComplex>.AcosInterface(value);

	/// <summary>
	/// Вычисляет гиперболический арккосинус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля, для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для отрицательных чисел - неопределенность;<br />
	/// в остальных случаях - гиперболический арккосинус данного числа.
	/// </returns>
	public LongComplex Acosh() => IComplexNumber<LongReal, LongComplex>.AcoshInterface(this);

	/// <summary>
	/// Вычисляет гиперболический арккосинус указанного числа.
	/// </summary>
	/// <param name="value">Число, являющееся аргументом данной функции
	/// (эта функция статическая и зависит только от аргумента).</param>
	/// <returns>
	/// Для нуля, для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше 1 - неопределенность;<br />
	/// в остальных случаях - гиперболический арккосинус данного числа.
	/// </returns>
	public static LongComplex Acosh(LongComplex value) => IComplexNumber<LongReal, LongComplex>.AcoshInterface(value);

	/// <summary>
	/// Вычисляет арксинус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше 1 - неопределенность;<br />
	/// в остальных случаях - арксинус данного числа.
	/// </returns>
	public LongComplex Asin() => IComplexNumber<LongReal, LongComplex>.AsinInterface(this);

	/// <summary>
	/// Вычисляет арксинус указанного числа.
	/// </summary>
	/// <param name="value">Число, являющееся аргументом данной функции
	/// (эта функция статическая и зависит только от аргумента).</param>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше 1 - неопределенность;<br />
	/// в остальных случаях - арксинус данного числа.
	/// </returns>
	public static LongComplex Asin(LongComplex value) => IComplexNumber<LongReal, LongComplex>.AsinInterface(value);

	/// <summary>
	/// Вычисляет гиперболический арксинус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// в остальных случаях - гиперболический арксинус данного числа.
	/// </returns>
	public LongComplex Asinh() => IComplexNumber<LongReal, LongComplex>.AsinhInterface(this);

	/// <summary>
	/// Вычисляет гиперболический арксинус указанного числа.
	/// </summary>
	/// <param name="value">Число, являющееся аргументом данной функции
	/// (эта функция статическая и зависит только от аргумента).</param>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// в остальных случаях - гиперболический арксинус данного числа.
	/// </returns>
	public static LongComplex Asinh(LongComplex value) => IComplexNumber<LongReal, LongComplex>.AsinhInterface(value);

	/// <summary>
	/// Вычисляет арктангенс данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше 1 - неопределенность;<br />
	/// в остальных случаях - арктангенс данного числа.
	/// </returns>
	public LongComplex Atan() => IComplexNumber<LongReal, LongComplex>.AtanInterface(this);

	/// <summary>
	/// Вычисляет арктангенс указанного числа.
	/// </summary>
	/// <param name="value">Число, являющееся аргументом данной функции
	/// (эта функция статическая и зависит только от аргумента).</param>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше 1 - неопределенность;<br />
	/// в остальных случаях - арктангенс данного числа.
	/// </returns>
	public static LongComplex Atan(LongComplex value) => IComplexNumber<LongReal, LongComplex>.AtanInterface(value);

	/// <summary>
	/// Вычисляет гиперболический арктангенс данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше 1 - неопределенность;<br />
	/// в остальных случаях - гиперболический арктангенс данного числа.
	/// </returns>
	public LongComplex Atanh() => IComplexNumber<LongReal, LongComplex>.AtanhInterface(this);

	/// <summary>
	/// Вычисляет гиперболический арктангенс указанного числа.
	/// </summary>
	/// <param name="value">Число, являющееся аргументом данной функции
	/// (эта функция статическая и зависит только от аргумента).</param>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше 1 - неопределенность;<br />
	/// в остальных случаях - гиперболический арктангенс данного числа.
	/// </returns>
	public static LongComplex Atanh(LongComplex value) => IComplexNumber<LongReal, LongComplex>.AtanhInterface(value);

	public int CompareTo(object? obj) => throw new NotSupportedException(NoComparisons);
	public int CompareTo(LongComplex other) => throw new NotSupportedException(NoComparisons);

	/// <summary>
	/// Вычисляет комплексное сопряжение данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для неопределенности - неопределенность;<br />
	/// в остальных случаях - комплексное сопряжение данного числа.
	/// </returns>
	public LongComplex Conjugate() => IComplexNumber<LongReal, LongComplex>.ConjugateInterface(this);

	/// <summary>
	/// Вычисляет комплексное сопряжение указанного числа.
	/// </summary>
	/// <param name="value">Число, являющееся аргументом данной функции
	/// (эта функция статическая и зависит только от аргумента).</param>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для неопределенности - неопределенность;<br />
	/// в остальных случаях - комплексное сопряжение данного числа.
	/// </returns>
	public static LongComplex Conjugate(LongComplex value) => IComplexNumber<LongReal, LongComplex>.ConjugateInterface(value);

	/// <summary>
	/// Вычисляет косинус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - единица;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше Pi &lt;&lt; MantissaLength + 1 - неопределенность;<br />
	/// в остальных случаях - косинус данного числа.
	/// </returns>
	public LongComplex Cos() => IComplexNumber<LongReal, LongComplex>.CosInterface(this);

	/// <summary>
	/// Вычисляет косинус указанного числа.
	/// </summary>
	/// <param name="value">Число, являющееся аргументом данной функции
	/// (эта функция статическая и зависит только от аргумента).</param>
	/// <returns>
	/// Для нуля - единица;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше Pi &lt;&lt; MantissaLength + 1 - неопределенность;<br />
	/// в остальных случаях - косинус <paramref name="value"/>.
	/// </returns>
	public static LongComplex Cos(LongComplex value) => IComplexNumber<LongReal, LongComplex>.CosInterface(value);

	/// <summary>
	/// Вычисляет гиперболический косинус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - единица;<br />
	/// для плюс бесконечности и минус бесконечности - плюс бесконечность;<br />
	/// для неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше Pi &lt;&lt; MantissaLength + 1 - неопределенность;<br />
	/// в остальных случаях - гиперболический косинус данного числа.
	/// </returns>
	public LongComplex Cosh() => IComplexNumber<LongReal, LongComplex>.CoshInterface(this);

	/// <summary>
	/// Вычисляет гиперболический косинус указанного числа.
	/// </summary>
	/// <param name="value">Число, являющееся аргументом данной функции
	/// (эта функция статическая и зависит только от аргумента).</param>
	/// <returns>
	/// Для нуля - единица;<br />
	/// для плюс бесконечности и минус бесконечности - плюс бесконечность;<br />
	/// для неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше Pi &lt;&lt; MantissaLength + 1 - неопределенность;<br />
	/// в остальных случаях - гиперболический косинус <paramref name="value"/>.
	/// </returns>
	public static LongComplex Cosh(LongComplex value) => IComplexNumber<LongReal, LongComplex>.CosInterface(value);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see langword="byte"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(byte other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see langword="short"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(short other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see langword="ushort"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(ushort other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see langword="int"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(int other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see langword="uint"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(uint other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see langword="long"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(long other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see langword="ulong"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(ulong other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see cref="MpzT"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(MpzT other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see cref="MpuT"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(MpuT other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see langword="float"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(float other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see langword="double"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(double other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see langword="decimal"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(decimal other) => ((LongDecimal)Real).Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see cref="UnsignedLongReal"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(UnsignedLongReal other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see cref="UnsignedLongDecimal"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(UnsignedLongDecimal other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see cref="LongReal"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(LongReal other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see cref="LongDecimal"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(LongDecimal other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see cref="Complex"/>.
	/// См. описание <see cref="Equals(LongComplex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(Complex other) => Real.Equals(other.Real) && Imaginary.Equals(other.Imaginary);

	public bool Equals(LongComplex other) => Real.Equals(other.Real) && Imaginary.Equals(other.Imaginary);
	public override bool Equals([NotNullWhen(true)] object? obj) =>
		((IComplexNumber<LongReal, LongComplex>)this).EqualsInterface(obj);

	/// <summary>
	/// Вычисляет e в степени данного числа (экспоненту).
	/// </summary>
	/// <returns>
	/// Для нуля - единица;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для минус бесконечности - ноль;<br />
	/// для неопределенности - неопределенность;<br />
	/// в остальных случаях - e в степени данного числа (экспонента).
	/// </returns>
	public LongComplex Exp() => IComplexNumber<LongReal, LongComplex>.ExpInterface(this);

	/// <summary>
	/// Вычисляет e в степени указанного числа (экспоненту).
	/// </summary>
	/// <param name="value">Показатель для вычисления экспоненты.</param>
	/// <returns>
	/// Для нуля - единица;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для минус бесконечности - ноль;<br />
	/// для неопределенности - неопределенность;<br />
	/// в остальных случаях - e в степени <paramref name="value"/> (экспонента).
	/// </returns>
	public static LongComplex Exp(LongComplex value) => IComplexNumber<LongReal, LongComplex>.ExpInterface(value);

	public override int GetHashCode() => ((IComplexNumber<LongReal, LongComplex>)this).GetHashCodeInterface();
	public static bool IsCanonical(LongComplex value) => true;
	public static bool IsComplexNumber(LongComplex value) => true;
#pragma warning disable IDE0079 // Удалить ненужное подавление
	public static bool IsEvenInteger(LongComplex value) =>
		LongReal.IsEvenInteger(value.Real) && value.Imaginary == LongReal.Zero;
	public static bool IsFinite(LongComplex value) => LongReal.IsFinite(value.Real) && LongReal.IsFinite(value.Imaginary);
	public static bool IsImaginaryNumber(LongComplex value) => value.Imaginary != LongReal.Zero;
	/// <summary>Проверяет, является ли данное число бесконечностью какого-либо знака (возвращает true или false).</summary>
	public bool IsInfinity() => Real.IsInfinity() || Imaginary.IsInfinity();
	public static bool IsInfinity(LongComplex value) => value.IsInfinity();
	public static bool IsInteger(LongComplex value) => LongReal.IsInteger(value.Real) && value.Imaginary == LongReal.Zero;
	/// <summary>Проверяет, является ли данное число неопределенностью (возвращает true или false).</summary>
	public bool IsNaN() => Real.IsNaN() || Imaginary.IsNaN();
	public static bool IsNaN(LongComplex value) => value.IsNaN();
	public static bool IsNegative(LongComplex value) => value.Real < LongReal.Zero && value.Imaginary == LongReal.Zero;
	/// <summary>Проверяет, является ли данное число минус бесконечностью (возвращает true или false).</summary>
	public bool IsNegativeInfinity() => Real.IsNegativeInfinity() && Imaginary.IsZero();
	public static bool IsNegativeInfinity(LongComplex value) => value.IsNegativeInfinity();
	public static bool IsNormal(LongComplex value) => LongReal.IsNormal(value.Real) && LongReal.IsNormal(value.Imaginary);
	public static bool IsOddInteger(LongComplex value) => LongReal.IsOddInteger(value.Real) && value.Imaginary == LongReal.Zero;
	public static bool IsPositive(LongComplex value) => value.Real > LongReal.Zero && value.Imaginary == LongReal.Zero;
	/// <summary>Проверяет, является ли данное число плюс бесконечностью (возвращает true или false).</summary>
	public bool IsPositiveInfinity() => Real.IsPositiveInfinity() && Imaginary.IsZero();
	public static bool IsPositiveInfinity(LongComplex value) => value.IsPositiveInfinity();
	public static bool IsRealNumber(LongComplex value) => value.Imaginary == LongReal.Zero;
	public static bool IsSubnormal(LongComplex value) =>
		LongReal.IsSubnormal(value.Real) || LongReal.IsSubnormal(value.Imaginary);
	/// <summary>Проверяет, является ли данное число нулем (возвращает true или false).</summary>
	public bool IsZero() => Real.IsZero() && Imaginary.IsZero();
	public static bool IsZero(LongComplex value) => value.IsZero();

	/// <summary>
	/// Вычисляет натуральный логарифм данного числа (по основанию e).
	/// </summary>
	/// <returns>
	/// Для нуля - минус бесконечность;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для единицы - ноль;<br />
	/// в остальных случаях - натуральный логарифм данного числа.
	/// </returns>
	/// <remarks>Данный метод является альтернативным названием для <see cref="Log()">Log()</see>.</remarks>
	public LongComplex Ln() => IComplexNumber<LongReal, LongComplex>.LogInterface(this);

	/// <summary>
	/// Вычисляет натуральный логарифм указанного числа (по основанию e).
	/// </summary>
	/// <param name="value">Число для вычисления логарифма.</param>
	/// <returns>
	/// Для нуля - минус бесконечность;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для единицы - ноль;<br />
	/// в остальных случаях - натуральный логарифм <paramref name="value"/>.
	/// </returns>
	/// <remarks>
	/// Данный метод называется только Ln(), без варианта Log(), так как уже существует метод
	/// <see cref="Log(LongReal)">Log()</see> с одним параметром типа <see cref="LongReal"/>,
	/// а два метода с одинаковыми количеством и типами параметров невозможны,
	/// даже если один статический, а другой экземплярный.
	/// </remarks>
	public static LongComplex Ln(LongComplex value) => IComplexNumber<LongReal, LongComplex>.LogInterface(value);

	/// <summary>
	/// Вычисляет натуральный логарифм данного числа (по основанию e).
	/// </summary>
	/// <returns>
	/// Для нуля - минус бесконечность;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для единицы - ноль;<br />
	/// в остальных случаях - натуральный логарифм данного числа.
	/// </returns>
	/// <remarks>Данный метод также имеет альтернативное название <see cref="Ln()">Ln()</see>.</remarks>
	public LongComplex Log() => IComplexNumber<LongReal, LongComplex>.LogInterface(this);

	/// <summary>
	/// Вычисляет логарифм данного числа по основанию <paramref name="base"/>.
	/// </summary>
	/// <param name="base">Основание логарифма.</param>
	/// <returns>
	/// Для нуля - минус бесконечность;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для единицы - ноль;<br />
	/// в остальных случаях - логарифм данного числа по основанию <paramref name="base"/>.
	/// </returns>
	public LongComplex Log(LongReal @base) => IComplexNumber<LongReal, LongComplex>.LogInterface(this, @base);

	/// <summary>
	/// Вычисляет логарифм указанного числа по указанному основанию.
	/// </summary>
	/// <param name="value">Число для вычисления логарифма.</param>
	/// <param name="base">Основание логарифма.</param>
	/// <returns>
	/// Для нуля - минус бесконечность;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для единицы - ноль;<br />
	/// в остальных случаях - логарифм <paramref name="value"/> по основанию <paramref name="base"/>.
	/// </returns>
	public static LongComplex Log(LongComplex value, LongReal @base) =>
		IComplexNumber<LongReal, LongComplex>.LogInterface(value, @base);

	/// <summary>
	/// Вычисляет логарифм данного числа по основанию 2.
	/// </summary>
	/// <returns>
	/// Для нуля - минус бесконечность;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для единицы - ноль;<br />
	/// в остальных случаях - логарифм данного числа по основанию 2.
	/// </returns>
	public LongComplex Log2() =>
		IComplexNumber<LongReal, LongComplex>.LogInterface(this, LongReal.Two);

	/// <summary>
	/// Вычисляет логарифм указанного числа по основанию 2.
	/// </summary>
	/// <param name="value">Число для вычисления логарифма.</param>
	/// <returns>
	/// Для нуля - минус бесконечность;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для единицы - ноль;<br />
	/// в остальных случаях - логарифм <paramref name="value"/> по основанию 2.
	/// </returns>
	public static LongComplex Log2(LongComplex value) =>
		IComplexNumber<LongReal, LongComplex>.LogInterface(value, LongReal.Two);

	/// <summary>
	/// Вычисляет логарифм данного числа по основанию 10.
	/// </summary>
	/// <returns>
	/// Для нуля - минус бесконечность;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для единицы - ноль;<br />
	/// в остальных случаях - логарифм данного числа по основанию 10.
	/// </returns>
	public LongComplex Log10() => IComplexNumber<LongReal, LongComplex>.LogInterface(this, 10d);

	/// <summary>
	/// Вычисляет логарифм указанного числа по основанию 10.
	/// </summary>
	/// <param name="value">Число для вычисления логарифма.</param>
	/// <returns>
	/// Для нуля - минус бесконечность;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для единицы - ноль;<br />
	/// в остальных случаях - логарифм <paramref name="value"/> по основанию 10.
	/// </returns>
	public static LongComplex Log10(LongComplex value) => IComplexNumber<LongReal, LongComplex>.LogInterface(value, 10d);

	public static LongComplex MaxMagnitude(LongComplex x, LongComplex y) => Abs(MaxMagnitudeNumber(x, y));
	public static LongComplex MaxMagnitudeNumber(LongComplex x, LongComplex y) => Abs(x) > Abs(y) ? x : y;
	public static LongComplex MinMagnitude(LongComplex x, LongComplex y) => Abs(MinMagnitudeNumber(x, y));
	public static LongComplex MinMagnitudeNumber(LongComplex x, LongComplex y) => Abs(x) < Abs(y) ? x : y;
	public static LongComplex Parse(ReadOnlySpan<char> s) => Parse(s, NumberStyles.Float, null);
	public static LongComplex Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s, NumberStyles.Float, provider);
	public static LongComplex Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider) =>
		IComplexNumber<LongReal, LongComplex>.ParseInterface(s, style, provider);
	public static LongComplex Parse(string s) => Parse(s.AsSpan(), NumberStyles.Float, null);
	public static LongComplex Parse(string s, IFormatProvider? provider) => Parse(s.AsSpan(), NumberStyles.Float, provider);
	public static LongComplex Parse(string s, NumberStyles style, IFormatProvider? provider) =>
		Parse(s.AsSpan(), style, provider);

	/// <summary>
	/// Возводит данное число в указанную степень.
	/// </summary>
	/// <param name="exponent">Показатель степени, в которую нужно возвести данное число.</param>
	/// <returns>Результат возведения в степень.</returns>
	public LongComplex Power(int exponent) => IComplexNumber<LongReal, LongComplex>.PowInterface(this, exponent);

	/// <summary>
	/// Вычисляет данное число в степени указанного числа.
	/// </summary>
	/// <param name="exponent">Показатель для вычисления степени.</param>
	/// <returns>
	/// Для нуля - единица;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для минус бесконечности - ноль;<br />
	/// для неопределенности - неопределенность;<br />
	/// в остальных случаях - данное число в степени <paramref name="exponent"/>.
	/// </returns>
	public LongComplex Power(LongReal exponent) => IComplexNumber<LongReal, LongComplex>.PowInterface(this, exponent);

	/// <summary>
	/// Вычисляет указанное основание в степени указанного показателя.
	/// </summary>
	/// <param name="base">Основание для вычисления степени.</param>
	/// <param name="exponent">Показатель для вычисления степени.</param>
	/// <returns>
	/// Для нуля - единица;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для минус бесконечности - ноль;<br />
	/// для неопределенности - неопределенность;<br />
	/// в остальных случаях - <paramref name="base"/> в степени <paramref name="exponent"/>.
	/// </returns>
	public static LongComplex Power(LongComplex @base, LongReal exponent) => @base.Power(exponent);

	/// <summary>
	/// Вычисляет данное число в степени указанного числа.
	/// </summary>
	/// <param name="exponent">Показатель для вычисления степени.</param>
	/// <returns>
	/// Для нуля - единица;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для минус бесконечности - ноль;<br />
	/// для неопределенности - неопределенность;<br />
	/// в остальных случаях - данное число в степени <paramref name="exponent"/>.
	/// </returns>
	public LongComplex Power(LongComplex exponent) => IComplexNumber<LongReal, LongComplex>.PowInterface(this, exponent);

	/// <summary>
	/// Вычисляет указанное основание в степени указанного показателя.
	/// </summary>
	/// <param name="base">Основание для вычисления степени.</param>
	/// <param name="exponent">Показатель для вычисления степени.</param>
	/// <returns>
	/// Для нуля - единица;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для минус бесконечности - ноль;<br />
	/// для неопределенности - неопределенность;<br />
	/// в остальных случаях - <paramref name="base"/> в степени <paramref name="exponent"/>.
	/// </returns>
	public static LongComplex Power(LongComplex @base, LongComplex exponent) => @base.Power(exponent);

	/// <summary>
	/// Вычисляет число, обратное данному (1 / x).
	/// </summary>
	/// <returns>
	/// Для нуля - плюс бесконечность;<br />
	/// для плюс бесконечности или для минус бесконечности - ноль;<br />
	/// для неопределенности - неопределенность;<br />
	/// в остальных случаях - число, обратное данному (1 / x).
	/// </returns>
	public LongComplex Reciproc() => IComplexNumber<LongReal, LongComplex>.ReciprocInterface(this);

	/// <summary>
	/// Вычисляет синус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше Pi &lt;&lt; MantissaLength + 1 - неопределенность;<br />
	/// в остальных случаях - синус данного числа.
	/// </returns>
	public LongComplex Sin() => IComplexNumber<LongReal, LongComplex>.SinInterface(this);

	/// <summary>
	/// Вычисляет синус указанного числа.
	/// </summary>
	/// <param name="value">Число, являющееся аргументом данной функции
	/// (эта функция статическая и зависит только от аргумента).</param>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше Pi &lt;&lt; MantissaLength + 1 - неопределенность;<br />
	/// в остальных случаях - синус <paramref name="value"/>.
	/// </returns>
	public static LongComplex Sin(LongComplex value) => IComplexNumber<LongReal, LongComplex>.SinInterface(value);

	/// <summary>
	/// Вычисляет гиперболический синус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// в остальных случаях - гиперболический синус данного числа.
	/// </returns>
	public LongComplex Sinh() => IComplexNumber<LongReal, LongComplex>.SinhInterface(this);

	/// <summary>
	/// Вычисляет гиперболический синус указанного числа.
	/// </summary>
	/// <param name="value">Число, являющееся аргументом данной функции
	/// (эта функция статическая и зависит только от аргумента).</param>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// в остальных случаях - гиперболический синус <paramref name="value"/>.
	/// </returns>
	public static LongComplex Sinh(LongComplex value) => IComplexNumber<LongReal, LongComplex>.SinhInterface(value);

	/// <summary>
	/// Вычисляет квадратный корень данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// в остальных случаях - арифметический квадратный корень данного числа.
	/// </returns>
	public LongComplex Sqrt() => IComplexNumber<LongReal, LongComplex>.SqrtInterface(this);

	/// <summary>
	/// Вычисляет квадратный корень указанного числа.
	/// </summary>
	/// <param name="value">Число для извлечения квадратного корня.</param>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// в остальных случаях - арифметический квадратный корень <paramref name="value"/>.
	/// </returns>
	public static LongComplex Sqrt(LongComplex value) => IComplexNumber<LongReal, LongComplex>.SqrtInterface(value);

	/// <summary>
	/// Вычисляет квадрат данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для минус бесконечности - плюс бесконечность;<br />
	/// для неопределенности - неопределенность;<br />
	/// в остальных случаях - квадрат данного числа.
	/// </returns>
	public LongComplex Square() => IComplexNumber<LongReal, LongComplex>.SquareInterface(this);

	/// <summary>
	/// Вычисляет квадрат указанного числа.
	/// </summary>
	/// <param name="value">Число для извлечения квадратного корня.</param>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для минус бесконечности - плюс бесконечность;<br />
	/// для неопределенности - неопределенность;<br />
	/// в остальных случаях - квадрат <paramref name="value"/>.
	/// </returns>
	public static LongComplex Square(LongComplex value) => IComplexNumber<LongReal, LongComplex>.SquareInterface(value);

	/// <summary>
	/// Вычисляет тангенс данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше Pi &lt;&lt; MantissaLength + 1 - неопределенность;<br />
	/// в остальных случаях - тангенс данного числа.
	/// </returns>
	public LongComplex Tan() => IComplexNumber<LongReal, LongComplex>.TanInterface(this);

	/// <summary>
	/// Вычисляет тангенс указанного числа.
	/// </summary>
	/// <param name="value">Число, являющееся аргументом данной функции
	/// (эта функция статическая и зависит только от аргумента).</param>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше Pi &lt;&lt; MantissaLength + 1 - неопределенность;<br />
	/// в остальных случаях - тангенс <paramref name="value"/>.
	/// </returns>
	public static LongComplex Tan(LongComplex value) => IComplexNumber<LongReal, LongComplex>.TanInterface(value);

	/// <summary>
	/// Вычисляет гиперболический тангенс данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// в остальных случаях - гиперболический тангенс данного числа.
	/// </returns>
	public LongComplex Tanh() => IComplexNumber<LongReal, LongComplex>.TanhInterface(this);

	/// <summary>
	/// Вычисляет гиперболический тангенс указанного числа.
	/// </summary>
	/// <param name="value">Число, являющееся аргументом данной функции
	/// (эта функция статическая и зависит только от аргумента).</param>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// в остальных случаях - гиперболический тангенс <paramref name="value"/>.
	/// </returns>
	public static LongComplex Tanh(LongComplex value) => IComplexNumber<LongReal, LongComplex>.TanhInterface(value);

	/// <summary>
	/// Преобразует данное число в массив байт.
	/// </summary>
	/// <param name="order">Порядок записи: &lt; 0 - Little Endian, &gt; 0 - Big Endian.</param>
	/// <returns>Массив байт, из которого можно восстановить данное число,
	/// с явным указанием длины мантиссы или без такового.</returns>
	/// <remarks>
	/// В данном типе порядок записи ни на что не влияет, оставлен только для унификации.
	/// </remarks>
	public byte[] ToByteArray(int order)
	{
		var bytes = GC.AllocateUninitializedArray<byte>(sizeof(int) + Real.GetByteCount() + Imaginary.GetByteCount());
		if (order < 0 && TryWriteLittleEndian(bytes, out var bytesWritten) && bytesWritten == bytes.Length)
			return bytes;
		else if (order > 0 && TryWriteBigEndian(bytes, out bytesWritten) && bytesWritten == bytes.Length)
			return bytes;
		else
			throw new InvalidOperationException("Ошибка, не удалось преобразовать в массив байт.");
	}

	public override string ToString() => ((IComplexNumber<LongReal, LongComplex>)this).ToStringInterface();
	public string ToString(IFormatProvider? formatProvider) =>
		((IComplexNumber<LongReal, LongComplex>)this).ToStringInterface(formatProvider);
	public string ToString(string? format) => ((IComplexNumber<LongReal, LongComplex>)this).ToStringInterface(format);
	public string ToString(string? format, IFormatProvider? formatProvider) =>
		((IComplexNumber<LongReal, LongComplex>)this).ToStringInterface(format, formatProvider);

	public static bool TryConvertFromChecked<TOther>(TOther value, [MaybeNullWhen(false)] out LongComplex result)
		where TOther : INumberBase<TOther> => TryConvertFromTruncating(value, out result);
	public static bool TryConvertFromSaturating<TOther>(TOther value, [MaybeNullWhen(false)] out LongComplex result)
		where TOther : INumberBase<TOther> => TryConvertFromTruncating(value, out result);

	public static bool TryConvertFromTruncating<TOther>(TOther value, [MaybeNullWhen(false)] out LongComplex result)
		where TOther : INumberBase<TOther>
	{
		result = value switch
		{
			byte n => new((int)n),
			short n => new(n),
			ushort n => new((int)n),
			int n => new(n),
			uint n => new(n),
			long n => new(n),
			ulong n => new(n),
			MpzT n => new(n),
			MpuT n => new(n),
			float r => new(r),
			double r => new(r),
			decimal r => LongReal.TryConvertFromTruncating(r, out var lr) ? new(lr) : default,
			UnsignedLongReal r => new(r),
			UnsignedLongDecimal r => LongReal.TryConvertFromTruncating(r, out var r2) ? new(r2) : default,
			LongReal r => new(r),
			LongDecimal r => LongReal.TryConvertFromTruncating(r, out var r2) ? new(r2) : default,
			System.Numerics.Complex c => c,
			Complex c => c,
			LongComplex c => c,
			Deccomplex c => LongReal.TryConvertFromTruncating(c.Real, out var re)
				&& LongReal.TryConvertFromTruncating(c.Imaginary, out var im) ? new(re, im) : default,
			LongDeccomplex c => LongReal.TryConvertFromTruncating(c.Real, out var re)
				&& LongReal.TryConvertFromTruncating(c.Imaginary, out var im) ? new(re, im) : default,
			string s => TryParse(s, out var c) ? c : default,
			_ => default,
		};
		return result != default(LongComplex);
	}

	public static bool TryConvertToChecked<TOther>(LongComplex value, [MaybeNullWhen(false)] out TOther result)
		where TOther : INumberBase<TOther> => TryConvertToTruncating(value, out result);
	public static bool TryConvertToSaturating<TOther>(LongComplex value, [MaybeNullWhen(false)] out TOther result)
		where TOther : INumberBase<TOther> => TryConvertToTruncating(value, out result);

	public static bool TryConvertToTruncating<TOther>(LongComplex value, [MaybeNullWhen(false)] out TOther result)
		where TOther : INumberBase<TOther>
	{
		if (typeof(TOther) == typeof(Complex) && (Complex)value is TOther c)
		{
			result = c;
			return true;
		}
		else if (typeof(TOther) == typeof(Deccomplex) && (Deccomplex)(LongDeccomplex)value is TOther mc)
		{
			result = mc;
			return true;
		}
		else if (typeof(TOther) == typeof(LongComplex) && value is TOther lc)
		{
			result = lc;
			return true;
		}
		else if (typeof(TOther) == typeof(LongDeccomplex) && (LongDeccomplex)value is TOther lmc)
		{
			result = lmc;
			return true;
		}
		else
		{
			result = default;
			return false;
		}
	}

	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
		((System.Numerics.Complex)this).TryFormat(destination, out charsWritten, format, provider);
	/// <inheritdoc cref="TryParse(ReadOnlySpan{char}, IFormatProvider?, out Complex)"/>
	public static bool TryParse(ReadOnlySpan<char> s, [MaybeNullWhen(false)] out LongComplex result) =>
		TryParse(s, NumberStyles.None, null, out result);
	public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider,
		[MaybeNullWhen(false)] out LongComplex result) => TryParse(s, NumberStyles.None, provider, out result);

	public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider,
		[MaybeNullWhen(false)] out LongComplex result)
	{
		try
		{
			result = Parse(s, style, provider);
			return true;
		}
		catch (FormatException)
		{
			result = default;
			return false;
		}
	}

	/// <inheritdoc cref="TryParse(string, IFormatProvider?, out Complex)"/>
	public static bool TryParse([NotNullWhen(true)] string? s, [MaybeNullWhen(false)] out LongComplex result) =>
		TryParse(s.AsSpan(), NumberStyles.None, null, out result);
	public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider,
		[MaybeNullWhen(false)] out LongComplex result) => TryParse(s.AsSpan(), NumberStyles.None, provider, out result);
	public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider,
		[MaybeNullWhen(false)] out LongComplex result) => TryParse(s.AsSpan(), style, provider, out result);

	/// <inheritdoc cref="IBinaryInteger{TSelf}.TryWriteBigEndian"/>
	public bool TryWriteBigEndian(Span<byte> destination, out int bytesWritten)
	{
		if (destination.Length >= sizeof(int) && Real.GetByteCount() is var realLength
			&& BitConverter.TryWriteBytes(destination, realLength) && destination.Length >= sizeof(int) + realLength
			&& Real.TryWriteBigEndian(destination.Slice(sizeof(int), realLength), out var realBytesWritten)
			&& Imaginary.TryWriteBigEndian(destination[(sizeof(int) + realBytesWritten)..], out var imaginaryBytesWritten)
			&& sizeof(int) + realBytesWritten + imaginaryBytesWritten == destination.Length)
		{
			bytesWritten = sizeof(int) + realBytesWritten + imaginaryBytesWritten;
			return true;
		}
		bytesWritten = 0;
		return false;
	}

	/// <inheritdoc cref="IBinaryInteger{TSelf}.TryWriteLittleEndian"/>
	public bool TryWriteLittleEndian(Span<byte> destination, out int bytesWritten)
	{
		if (destination.Length >= sizeof(int) && Real.GetByteCount() is var realLength
			&& BitConverter.TryWriteBytes(destination, realLength) && destination.Length >= sizeof(int) + realLength
			&& Real.TryWriteLittleEndian(destination.Slice(sizeof(int), realLength), out var realBytesWritten)
			&& Imaginary.TryWriteLittleEndian(destination[(sizeof(int) + realBytesWritten)..], out var imaginaryBytesWritten)
			&& sizeof(int) + realBytesWritten + imaginaryBytesWritten == destination.Length)
		{
			bytesWritten = sizeof(int) + realBytesWritten + imaginaryBytesWritten;
			return true;
		}
		bytesWritten = 0;
		return false;
	}

	public static implicit operator LongComplex(byte value) => new((uint)value);
	public static implicit operator LongComplex(short value) => new(value, LongReal.MinMantissaLength);
	public static implicit operator LongComplex(ushort value) => new((uint)value, LongReal.MinMantissaLength);
	public static implicit operator LongComplex(int value) => new(value, LongReal.MinMantissaLength);
	public static implicit operator LongComplex(uint value) => new(value);
	public static implicit operator LongComplex(long value) => new(value);
	public static implicit operator LongComplex(ulong value) => new(value);
	public static implicit operator LongComplex(MpzT value) => new(value);
	public static implicit operator LongComplex(MpuT value) => new(value);
	public static implicit operator LongComplex(float value) => new((double)value);
	public static implicit operator LongComplex(double value) => new(value);
	public static explicit operator LongComplex(decimal value) => new(value);
	public static implicit operator LongComplex(UnsignedLongReal value) => new(value);
	public static implicit operator LongComplex(LongReal value) => new(value);
	public static implicit operator LongComplex(Complex value) => new(value);
	public static implicit operator LongComplex(System.Numerics.Complex value) => new(value.Real, value.Imaginary);
	public static explicit operator Complex(LongComplex value) => new((double)value.Real, (double)value.Imaginary);
	public static explicit operator System.Numerics.Complex(LongComplex value) =>
		new((double)value.Real, (double)value.Imaginary);

	public static LongComplex operator +(LongComplex value) => value;
	public static LongComplex operator -(LongComplex value) => -(IComplexNumber<LongReal, LongComplex>)value;
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(byte left, LongComplex right) => right + left;
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(LongComplex left, byte right) =>
		new(left.Real + right, left.Imaginary);
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(short left, LongComplex right) => right + left;
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(LongComplex left, short right) =>
		new(left.Real + right, left.Imaginary);
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(ushort left, LongComplex right) => right + left;
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(LongComplex left, ushort right) =>
		new(left.Real + right, left.Imaginary);
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(int left, LongComplex right) => right + left;
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(LongComplex left, int right) =>
		new(left.Real + right, left.Imaginary);
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(uint left, LongComplex right) => right + left;
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(LongComplex left, uint right) =>
		new(left.Real + right, left.Imaginary);
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(long left, LongComplex right) => right + left;
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(LongComplex left, long right) =>
		new(left.Real + right, left.Imaginary);
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(ulong left, LongComplex right) => right + left;
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(LongComplex left, ulong right) =>
		new(left.Real + right, left.Imaginary);
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(MpuT left, LongComplex right) => right + left;
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(LongComplex left, MpuT right) =>
		new(left.Real + right, left.Imaginary);
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(MpzT left, LongComplex right) => right + left;
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(LongComplex left, MpzT right) =>
		new(left.Real + right, left.Imaginary);
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator +(decimal left, LongComplex right) => right + left;
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator +(LongComplex left, decimal right) =>
		new(left.Real + right, left.Imaginary);
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(LongReal left, LongComplex right) => right + left;
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongComplex operator +(LongComplex left, LongReal right) =>
		new(left.Real + right, left.Imaginary);
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator +(LongDecimal left, LongComplex right) => right + left;
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator +(LongComplex left, LongDecimal right) =>
		new(left.Real + right, left.Imaginary);
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator +(Deccomplex left, LongComplex right) => right + left;
	/// <inheritdoc cref="operator +(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator +(LongComplex left, Deccomplex right) => (LongDeccomplex)left + right;
	public static LongComplex operator +(LongComplex left, LongComplex right) =>
		(IComplexNumber<LongReal, LongComplex>)left + right;
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(byte left, LongComplex right) => -(right - left);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(LongComplex left, byte right) =>
		new(left.Real - right, left.Imaginary);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(short left, LongComplex right) => -(right - left);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(LongComplex left, short right) =>
		new(left.Real - right, left.Imaginary);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(ushort left, LongComplex right) => -(right - left);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(LongComplex left, ushort right) =>
		new(left.Real - right, left.Imaginary);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(int left, LongComplex right) => -(right - left);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(LongComplex left, int right) =>
		new(left.Real - right, left.Imaginary);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(uint left, LongComplex right) => -(right - left);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(LongComplex left, uint right) =>
		new(left.Real - right, left.Imaginary);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(long left, LongComplex right) => -(right - left);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(LongComplex left, long right) =>
		new(left.Real - right, left.Imaginary);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(ulong left, LongComplex right) => -(right - left);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(LongComplex left, ulong right) =>
		new(left.Real - right, left.Imaginary);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(MpuT left, LongComplex right) => -(right - left);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(LongComplex left, MpuT right) =>
		new(left.Real - right, left.Imaginary);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(MpzT left, LongComplex right) => -(right - left);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(LongComplex left, MpzT right) =>
		new(left.Real - right, left.Imaginary);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator -(decimal left, LongComplex right) => -(right - left);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator -(LongComplex left, decimal right) =>
		new(left.Real - right, left.Imaginary);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(LongReal left, LongComplex right) => -(right - left);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongComplex operator -(LongComplex left, LongReal right) =>
		new(left.Real - right, left.Imaginary);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator -(LongDecimal left, LongComplex right) => -(right - left);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator -(LongComplex left, LongDecimal right) =>
		new(left.Real - right, left.Imaginary);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator -(Deccomplex left, LongComplex right) => -(right - left);
	/// <inheritdoc cref="operator -(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator -(LongComplex left, Deccomplex right) => (LongDeccomplex)left - right;
	public static LongComplex operator -(LongComplex left, LongComplex right) =>
		(IComplexNumber<LongReal, LongComplex>)left - right;
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(byte left, LongComplex right) => right * left;
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(LongComplex left, byte right) =>
		new(left.Real * right, left.Imaginary * right);
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(short left, LongComplex right) => right * left;
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(LongComplex left, short right) =>
		new(left.Real * right, left.Imaginary * right);
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(ushort left, LongComplex right) => right * left;
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(LongComplex left, ushort right) =>
		new(left.Real * right, left.Imaginary * right);
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(int left, LongComplex right) => right * left;
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(LongComplex left, int right) =>
		new(left.Real * right, left.Imaginary * right);
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(uint left, LongComplex right) => right * left;
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(LongComplex left, uint right) =>
		new(left.Real * right, left.Imaginary * right);
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(long left, LongComplex right) => right * left;
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(LongComplex left, long right) =>
		new(left.Real * right, left.Imaginary * right);
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(ulong left, LongComplex right) => right * left;
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(LongComplex left, ulong right) =>
		new(left.Real * right, left.Imaginary * right);
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(MpuT left, LongComplex right) => right * left;
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(LongComplex left, MpuT right) =>
		new(left.Real * right, left.Imaginary * right);
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(MpzT left, LongComplex right) => right * left;
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(LongComplex left, MpzT right) =>
		new(left.Real * right, left.Imaginary * right);
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator *(decimal left, LongComplex right) => right * left;
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator *(LongComplex left, decimal right) =>
		new(left.Real * right, left.Imaginary * right);
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(LongReal left, LongComplex right) => right * left;
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongComplex operator *(LongComplex left, LongReal right) =>
		new(left.Real * right, left.Imaginary * right);
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator *(LongDecimal left, LongComplex right) => right * left;
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator *(LongComplex left, LongDecimal right) =>
		new(left.Real * right, left.Imaginary * right);
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator *(Deccomplex left, LongComplex right) => right * left;
	/// <inheritdoc cref="operator *(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator *(LongComplex left, Deccomplex right) => (LongDeccomplex)left * right;
	public static LongComplex operator *(LongComplex left, LongComplex right) =>
		(IComplexNumber<LongReal, LongComplex>)left * right;
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(byte left, LongComplex right) => (LongComplex)left / right;
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(LongComplex left, byte right) =>
		new(left.Real / right, left.Imaginary / right);
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(short left, LongComplex right) => (LongComplex)left / right;
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(LongComplex left, short right) =>
		new(left.Real / right, left.Imaginary / right);
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(ushort left, LongComplex right) => (LongComplex)left / right;
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(LongComplex left, ushort right) =>
		new(left.Real / right, left.Imaginary / right);
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(int left, LongComplex right) => (LongComplex)left / right;
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(LongComplex left, int right) =>
		new(left.Real / right, left.Imaginary / right);
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(uint left, LongComplex right) => (LongComplex)left / right;
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(LongComplex left, uint right) =>
		new(left.Real / right, left.Imaginary / right);
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(long left, LongComplex right) => (LongComplex)left / right;
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(LongComplex left, long right) =>
		new(left.Real / right, left.Imaginary / right);
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(ulong left, LongComplex right) => (LongComplex)left / right;
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(LongComplex left, ulong right) =>
		new(left.Real / right, left.Imaginary / right);
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(MpuT left, LongComplex right) => (LongComplex)left / right;
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(LongComplex left, MpuT right) =>
		new(left.Real / right, left.Imaginary / right);
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(MpzT left, LongComplex right) => (LongComplex)left / right;
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(LongComplex left, MpzT right) =>
		new(left.Real / right, left.Imaginary / right);
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator /(decimal left, LongComplex right) => (LongComplex)left / right;
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator /(LongComplex left, decimal right) =>
		new(left.Real / right, left.Imaginary / right);
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(LongReal left, LongComplex right) => (LongComplex)left / right;
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongComplex operator /(LongComplex left, LongReal right) =>
		new(left.Real / right, left.Imaginary / right);
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator /(LongDecimal left, LongComplex right) => (LongDeccomplex)left / right;
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator /(LongComplex left, LongDecimal right) =>
		new(left.Real / right, left.Imaginary / right);
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator /(Deccomplex left, LongComplex right) => (LongDeccomplex)left / right;
	/// <inheritdoc cref="operator /(LongComplex, LongComplex)"/>
	public static LongDeccomplex operator /(LongComplex left, Deccomplex right) => (LongDeccomplex)left / right;
	public static LongComplex operator /(LongComplex left, LongComplex right) =>
		(IComplexNumber<LongReal, LongComplex>)left / right;
	static LongComplex IModulusOperators<LongComplex, LongComplex, LongComplex>.operator %(LongComplex left,
		LongComplex right) => throw new NotSupportedException("Ошибка, остаток от деления не определен для комплексных чисел.");
	/// <inheritdoc cref="IShiftOperators{TSelf, int, TSelf}.operator {{"/>
	public static LongComplex operator <<(LongComplex x, int shiftAmount) =>
		new(LongReal.IsNaN(x.Imaginary) ? LongReal.NaN : x.Real << shiftAmount,
			LongReal.IsNaN(x.Real) ? LongReal.NaN : x.Imaginary << shiftAmount);
	/// <inheritdoc cref="IShiftOperators{TSelf, int, TSelf}.operator {{"/>
	public static LongComplex operator <<(LongComplex x, UnsignedLongReal shiftAmount) =>
		new(LongReal.IsNaN(x.Imaginary) ? LongReal.NaN : x.Real << shiftAmount,
			LongReal.IsNaN(x.Real) ? LongReal.NaN : x.Imaginary << shiftAmount);
	/// <inheritdoc cref="IShiftOperators{TSelf, int, TSelf}.operator }}"/>
	public static LongComplex operator >>(LongComplex x, int shiftAmount) =>
		new(LongReal.IsNaN(x.Imaginary) ? LongReal.NaN : x.Real >> shiftAmount,
			LongReal.IsNaN(x.Real) ? LongReal.NaN : x.Imaginary >> shiftAmount);
	/// <inheritdoc cref="IShiftOperators{TSelf, int, TSelf}.operator }}"/>
	public static LongComplex operator >>(LongComplex x, UnsignedLongReal shiftAmount) =>
		new(LongReal.IsNaN(x.Imaginary) ? LongReal.NaN : x.Real >> shiftAmount,
			LongReal.IsNaN(x.Real) ? LongReal.NaN : x.Imaginary >> shiftAmount);
	public static LongComplex operator ++(LongComplex value) => new(value.Real + 1d, value.Imaginary);
	public static LongComplex operator --(LongComplex value) => new(value.Real - 1d, value.Imaginary);
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(byte left, LongComplex right) => right == left;
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongComplex left, byte right) =>
		left.Real == right && left.Imaginary.IsZero();
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(short left, LongComplex right) => right == left;
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongComplex left, short right) =>
		left.Real == right && left.Imaginary.IsZero();
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(ushort left, LongComplex right) => right == left;
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongComplex left, ushort right) =>
		left.Real == right && left.Imaginary.IsZero();
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(int left, LongComplex right) => right == left;
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongComplex left, int right) =>
		left.Real == right && left.Imaginary.IsZero();
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(uint left, LongComplex right) => right == left;
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongComplex left, uint right) =>
		left.Real == right && left.Imaginary.IsZero();
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(long left, LongComplex right) => right == left;
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongComplex left, long right) =>
		left.Real == right && left.Imaginary.IsZero();
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(ulong left, LongComplex right) => right == left;
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongComplex left, ulong right) =>
		left.Real == right && left.Imaginary.IsZero();
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(MpuT left, LongComplex right) => right == left;
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongComplex left, MpuT right) =>
		left.Real == right && left.Imaginary.IsZero();
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(MpzT left, LongComplex right) => right == left;
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongComplex left, MpzT right) =>
		left.Real == right && left.Imaginary.IsZero();
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(decimal left, LongComplex right) => right == left;
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongComplex left, decimal right) =>
		left.Real == right && left.Imaginary.IsZero();
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongReal left, LongComplex right) => right == left;
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongComplex left, LongReal right) =>
		left.Real == right && left.Imaginary.IsZero();
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongDecimal left, LongComplex right) => right == left;
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongComplex left, LongDecimal right) =>
		left.Real == right && left.Imaginary.IsZero();
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(Deccomplex left, LongComplex right) => right == left;
	/// <inheritdoc cref="operator ==(LongComplex, LongComplex)"/>
	public static bool operator ==(LongComplex left, Deccomplex right) => (LongDeccomplex)left == right;
	/// <inheritdoc cref="IEqualityOperators{LongComplex, LongComplex, bool}.operator =="/>
	public static bool operator ==(LongComplex left, LongComplex right) =>
		left.Real == right.Real && left.Imaginary == right.Imaginary;
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(byte left, LongComplex right) => right != left;
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongComplex left, byte right) =>
		left.Real != right || !left.Imaginary.IsZero();
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(short left, LongComplex right) => right != left;
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongComplex left, short right) =>
		left.Real != right || !left.Imaginary.IsZero();
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(ushort left, LongComplex right) => right != left;
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongComplex left, ushort right) =>
		left.Real != right || !left.Imaginary.IsZero();
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(int left, LongComplex right) => right != left;
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongComplex left, int right) =>
		left.Real != right || !left.Imaginary.IsZero();
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(uint left, LongComplex right) => right != left;
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongComplex left, uint right) =>
		left.Real != right || !left.Imaginary.IsZero();
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(long left, LongComplex right) => right != left;
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongComplex left, long right) =>
		left.Real != right || !left.Imaginary.IsZero();
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(ulong left, LongComplex right) => right != left;
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongComplex left, ulong right) =>
		left.Real != right || !left.Imaginary.IsZero();
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(MpuT left, LongComplex right) => right != left;
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongComplex left, MpuT right) =>
		left.Real != right || !left.Imaginary.IsZero();
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(MpzT left, LongComplex right) => right != left;
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongComplex left, MpzT right) =>
		left.Real != right || !left.Imaginary.IsZero();
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(decimal left, LongComplex right) => right != left;
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongComplex left, decimal right) =>
		left.Real != right || !left.Imaginary.IsZero();
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongReal left, LongComplex right) => right != left;
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongComplex left, LongReal right) =>
		left.Real != right || !left.Imaginary.IsZero();
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongDecimal left, LongComplex right) => right != left;
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongComplex left, LongDecimal right) =>
		left.Real != right || !left.Imaginary.IsZero();
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(Deccomplex left, LongComplex right) => right != left;
	/// <inheritdoc cref="operator !=(LongComplex, LongComplex)"/>
	public static bool operator !=(LongComplex left, Deccomplex right) => (LongDeccomplex)left != right;
	/// <inheritdoc cref="IEqualityOperators{LongComplex, LongComplex, bool}.operator !="/>
	public static bool operator !=(LongComplex left, LongComplex right) =>
		left.Real != right.Real || left.Imaginary != right.Imaginary;
#pragma warning disable S3877
	static bool IComparisonOperators<LongComplex, LongComplex, bool>.operator >=(LongComplex left, LongComplex right) =>
		throw new NotSupportedException(NoComparisons);
	static bool IComparisonOperators<LongComplex, LongComplex, bool>.operator <=(LongComplex left, LongComplex right) =>
		throw new NotSupportedException(NoComparisons);
	static bool IComparisonOperators<LongComplex, LongComplex, bool>.operator >(LongComplex left, LongComplex right) =>
		throw new NotSupportedException(NoComparisons);
	static bool IComparisonOperators<LongComplex, LongComplex, bool>.operator <(LongComplex left, LongComplex right) =>
		throw new NotSupportedException(NoComparisons);
#pragma warning restore S3877
#pragma warning restore IDE0079 // Удалить ненужное подавление
}