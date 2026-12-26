global using NStar.Core;
global using NStar.Mpir;
global using System;
global using System.Diagnostics.CodeAnalysis;
global using System.Globalization;
global using System.Numerics;
global using static NStar.Core.Extents;
global using static RedStarMath.IComplexNumber<double, RedStarMath.Complex>;

namespace RedStarMath;
/// <summary>
/// Представляет базовое комплексное число в RedStarMath, как <see cref="System.Numerics.Complex"/>,
/// только с бо́льшим количеством методов, с действительной и мнимой частями типа <see langword="double"/>.
/// </summary>
/// <param name="real">Действительная часть комплексного числа.</param>
/// <param name="imaginary">Мнимая часть комплексного числа.</param>
#pragma warning disable CA2260 // Используйте правильный параметр типа
public readonly struct Complex(double real, double imaginary) : IComplexNumber<double, Complex>, IMpzTEquatable
#pragma warning restore CA2260 // Используйте правильный параметр типа
{
	public Complex(ReadOnlySpan<byte> bytes, int order) : this(bytes.Length < sizeof(double) << 1
		? throw new ArgumentException(TooShort)
		: BitConverter.ToDouble(bytes), BitConverter.ToDouble(bytes[sizeof(double)..])) => _ = order;

	public static Complex AdditiveIdentity => Zero;
	static Func<double, double, Complex> IComplexNumber<double, Complex>.Creator => (real, imaginary) => new(real, imaginary);
	/// <inheritdoc cref="IFloatingPointConstants{double}.E"/>
	public static Complex E => new(double.E, 0d);
	public double Imaginary { get; } = imaginary;
	public double Magnitude => ((IComplexNumber<double, Complex>)this).MagnitudeInterface;
	public static Complex MultiplicativeIdentity => One;
	/// <inheritdoc cref="double.NaN"/>
	public static Complex NaN { get; } = new(double.NaN, 0d);
	/// <inheritdoc cref="double.NegativeInfinity"/>
	public static Complex NegativeInfinity { get; } = new(double.NegativeInfinity, 0d);
	/// <inheritdoc cref="ISignedNumber{double}.NegativeOne"/>
	public static Complex NegativeOne => new(-1d, 0d);
	public static Complex One => new(1d, 0d);
	public double Phase => ((IComplexNumber<double, Complex>)this).PhaseInterface;
	/// <inheritdoc cref="IFloatingPointConstants{double}.Pi"/>
	public static Complex Pi => new(double.Pi, 0d);
	/// <inheritdoc cref="double.PositiveInfinity"/>
	public static Complex PositiveInfinity { get; } = new(double.PositiveInfinity, 0d);
	public static int Radix => 2;
	public double Real { get; } = real;
	/// <inheritdoc cref="IFloatingPointConstants{double}.Tau"/>
	public static Complex Tau => new(double.Tau, 0d);
	public static Complex Zero => new(0d, 0d);

	/// <summary>
	/// Computes the absolute of this number.
	/// </summary>
	/// <returns>The absolute of this number.</returns>
	public double Abs() => AbsInterface(this);
	/// <inheritdoc cref="INumberBase{Complex}.Abs"/>
	public static double Abs(Complex value) => AbsInterface(value);
	static Complex INumberBase<Complex>.Abs(Complex value) => AbsInterface(value);

	/// <summary>
	/// Вычисляет арккосинус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - Pi &gt;&gt; 1;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше 1 - неопределенность;<br />
	/// в остальных случаях - арккосинус данного числа.
	/// </returns>
	public Complex Acos() => AcosInterface(this);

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
	public static Complex Acos(Complex value) => AcosInterface(value);

	/// <summary>
	/// Вычисляет гиперболический арккосинус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля, для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для отрицательных чисел - неопределенность;<br />
	/// в остальных случаях - гиперболический арккосинус данного числа.
	/// </returns>
	public Complex Acosh() => AcoshInterface(this);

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
	public static Complex Acosh(Complex value) => AcoshInterface(value);

	/// <summary>
	/// Вычисляет арксинус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше 1 - неопределенность;<br />
	/// в остальных случаях - арксинус данного числа.
	/// </returns>
	public Complex Asin() => AsinInterface(this);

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
	public static Complex Asin(Complex value) => AsinInterface(value);

	/// <summary>
	/// Вычисляет гиперболический арксинус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// в остальных случаях - гиперболический арксинус данного числа.
	/// </returns>
	public Complex Asinh() => AsinhInterface(this);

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
	public static Complex Asinh(Complex value) => AsinhInterface(value);

	/// <summary>
	/// Вычисляет арктангенс данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше 1 - неопределенность;<br />
	/// в остальных случаях - арктангенс данного числа.
	/// </returns>
	public Complex Atan() => AtanInterface(this);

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
	public static Complex Atan(Complex value) => AtanInterface(value);

	/// <summary>
	/// Вычисляет гиперболический арктангенс данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше 1 - неопределенность;<br />
	/// в остальных случаях - гиперболический арктангенс данного числа.
	/// </returns>
	public Complex Atanh() => AtanhInterface(this);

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
	public static Complex Atanh(Complex value) => AtanhInterface(value);

	public int CompareTo(object? obj) => throw new NotSupportedException(NoComparisons);
	public int CompareTo(Complex other) => throw new NotSupportedException(NoComparisons);

	/// <summary>
	/// Вычисляет комплексное сопряжение данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для неопределенности - неопределенность;<br />
	/// в остальных случаях - комплексное сопряжение данного числа.
	/// </returns>
	public Complex Conjugate() => ConjugateInterface(this);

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
	public static Complex Conjugate(Complex value) => ConjugateInterface(value);

	/// <summary>
	/// Вычисляет косинус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - единица;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше Pi &lt;&lt; MantissaLength + 1 - неопределенность;<br />
	/// в остальных случаях - косинус данного числа.
	/// </returns>
	public Complex Cos() => CosInterface(this);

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
	public static Complex Cos(Complex value) => CosInterface(value);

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
	public Complex Cosh() => CoshInterface(this);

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
	public static Complex Cosh(Complex value) => CosInterface(value);

#pragma warning disable IDE0079 // Удалить ненужное подавление
#pragma warning disable S1244
	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see langword="byte"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(byte other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see langword="short"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(short other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see langword="ushort"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(ushort other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see langword="int"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(int other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see langword="uint"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(uint other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see langword="long"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(long other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see langword="ulong"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(ulong other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see cref="MpzT"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(MpzT other) => other.Equals(Real) && Imaginary.Equals(0);

	/// <summary>
	/// Проверяет, равно ли данное число указанному числу типа <see cref="MpuT"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(MpuT other) => other.Equals(Real) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see langword="float"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(float other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see langword="double"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(double other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see langword="decimal"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(decimal other) => ((LongDecimal)Real).Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see cref="UnsignedLongReal"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(UnsignedLongReal other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see cref="UnsignedLongDecimal"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(UnsignedLongDecimal other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see cref="LongReal"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(LongReal other) => Real.Equals(other) && Imaginary.Equals(0);

	/// <summary>
	/// Сравнивает данное число с <see cref="LongDecimal"/>.
	/// См. описание <see cref="Equals(Complex)"/> для более подробных сведений.
	/// </summary>
	public bool Equals(LongDecimal other) => Real.Equals(other) && Imaginary.Equals(0);

	public bool Equals(Complex other) => Real.Equals(other.Real) && Imaginary.Equals(other.Imaginary);
	public override bool Equals([NotNullWhen(true)] object? obj) =>
		((IComplexNumber<double, Complex>)this).EqualsInterface(obj);
#pragma warning restore S1244
#pragma warning restore IDE0079 // Удалить ненужное подавление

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
	public Complex Exp() => ExpInterface(this);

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
	public static Complex Exp(Complex value) => ExpInterface(value);

	public static Complex FromPolarCoordinates(double magnitude, double phase)
	{
		var (sin, cos) = phase.SinCos();
		return new Complex(magnitude * cos, magnitude * sin);
	}

	public override int GetHashCode() => ((IComplexNumber<double, Complex>)this).GetHashCodeInterface();
	public static bool IsCanonical(Complex value) => true;
	public static bool IsComplexNumber(Complex value) => true;
#pragma warning disable IDE0079 // Удалить ненужное подавление
#pragma warning disable S1244
	public static bool IsEvenInteger(Complex value) => double.IsEvenInteger(value.Real) && value.Imaginary == 0d;
	public static bool IsFinite(Complex value) => double.IsFinite(value.Real) && double.IsFinite(value.Imaginary);
	public static bool IsImaginaryNumber(Complex value) => value.Imaginary != 0d;
	/// <summary>Проверяет, является ли данное число бесконечностью какого-либо знака (возвращает true или false).</summary>
	public bool IsInfinity() => double.IsInfinity(Real) || double.IsInfinity(Imaginary);
	public static bool IsInfinity(Complex value) => value.IsInfinity();
	public static bool IsInteger(Complex value) => double.IsInteger(value.Real) && value.Imaginary == 0d;
	/// <summary>Проверяет, является ли данное число неопределенностью (возвращает true или false).</summary>
	public bool IsNaN() => double.IsNaN(Real) || double.IsNaN(Imaginary);
	public static bool IsNaN(Complex value) => value.IsNaN();
	public static bool IsNegative(Complex value) => value.Real < 0d && value.Imaginary == 0d;
	/// <summary>Проверяет, является ли данное число минус бесконечностью (возвращает true или false).</summary>
	public bool IsNegativeInfinity() => double.IsNegativeInfinity(Real) && Imaginary == 0d;
	public static bool IsNegativeInfinity(Complex value) => value.IsNegativeInfinity();
	public static bool IsNormal(Complex value) => double.IsNormal(value.Real) && double.IsNormal(value.Imaginary);
	public static bool IsOddInteger(Complex value) => double.IsOddInteger(value.Real) && value.Imaginary == 0d;
	public static bool IsPositive(Complex value) => value.Real > 0d && value.Imaginary == 0d;
	/// <summary>Проверяет, является ли данное число плюс бесконечностью (возвращает true или false).</summary>
	public bool IsPositiveInfinity() => double.IsPositiveInfinity(Real) && Imaginary == 0d;
	public static bool IsPositiveInfinity(Complex value) => value.IsPositiveInfinity();
	public static bool IsRealNumber(Complex value) => value.Imaginary == 0d;
	public static bool IsSubnormal(Complex value) => double.IsSubnormal(value.Real) || double.IsSubnormal(value.Imaginary);
	/// <summary>Проверяет, является ли данное число нулем (возвращает true или false).</summary>
	public bool IsZero() => Real == 0d && Imaginary == 0d;
	public static bool IsZero(Complex value) => value.IsZero();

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
	public Complex Ln() => LogInterface(this);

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
	public static Complex Ln(Complex value) => LogInterface(value);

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
	public Complex Log() => LogInterface(this);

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
	public Complex Log(double @base) => LogInterface(this, @base);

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
	public static Complex Log(Complex value, double @base) => LogInterface(value, @base);

	/// <summary>
	/// Вычисляет логарифм данного числа по основанию 2.
	/// </summary>
	/// <returns>
	/// Для нуля - минус бесконечность;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для единицы - ноль;<br />
	/// в остальных случаях - логарифм данного числа по основанию 2.
	/// </returns>
	public Complex Log2() => LogInterface(this, 2d);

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
	public static Complex Log2(Complex value) => LogInterface(value, 2d);

	/// <summary>
	/// Вычисляет логарифм данного числа по основанию 10.
	/// </summary>
	/// <returns>
	/// Для нуля - минус бесконечность;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// для единицы - ноль;<br />
	/// в остальных случаях - логарифм данного числа по основанию 10.
	/// </returns>
	public Complex Log10() => LogInterface(this, 10d);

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
	public static Complex Log10(Complex value) => LogInterface(value, 10d);

	public static Complex MaxMagnitude(Complex x, Complex y) => Abs(MaxMagnitudeNumber(x, y));
	public static Complex MaxMagnitudeNumber(Complex x, Complex y) => Abs(x) > Abs(y) ? x : y;
	public static Complex MinMagnitude(Complex x, Complex y) => Abs(MinMagnitudeNumber(x, y));
	public static Complex MinMagnitudeNumber(Complex x, Complex y) => Abs(x) < Abs(y) ? x : y;
	public static Complex Parse(ReadOnlySpan<char> s) => Parse(s, NumberStyles.Float, null);
	public static Complex Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s, NumberStyles.Float, provider);
	public static Complex Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider) =>
		IComplexNumber<double, Complex>.ParseInterface(s, style, provider);
	public static Complex Parse(string s) => Parse(s.AsSpan(), NumberStyles.Float, null);
	public static Complex Parse(string s, IFormatProvider? provider) => Parse(s.AsSpan(), NumberStyles.Float, provider);
	public static Complex Parse(string s, NumberStyles style, IFormatProvider? provider) =>
		System.Numerics.Complex.Parse(s, style, provider);

	/// <summary>
	/// Возводит данное число в указанную степень.
	/// </summary>
	/// <param name="exponent">Показатель степени, в которую нужно возвести данное число.</param>
	/// <returns>Результат возведения в степень.</returns>
	public Complex Power(int exponent) => PowInterface(this, exponent);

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
	public Complex Power(double exponent) => PowInterface(this, exponent);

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
	public static Complex Power(Complex @base, double exponent) => @base.Power(exponent);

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
	public Complex Power(Complex exponent) => PowInterface(this, exponent);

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
	public static Complex Power(Complex @base, Complex exponent) => @base.Power(exponent);

	/// <summary>
	/// Вычисляет число, обратное данному (1 / x).
	/// </summary>
	/// <returns>
	/// Для нуля - плюс бесконечность;<br />
	/// для плюс бесконечности или для минус бесконечности - ноль;<br />
	/// для неопределенности - неопределенность;<br />
	/// в остальных случаях - число, обратное данному (1 / x).
	/// </returns>
	public Complex Reciproc() => ReciprocInterface(this);

	/// <summary>
	/// Вычисляет синус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше Pi &lt;&lt; MantissaLength + 1 - неопределенность;<br />
	/// в остальных случаях - синус данного числа.
	/// </returns>
	public Complex Sin() => SinInterface(this);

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
	public static Complex Sin(Complex value) => SinInterface(value);

	/// <summary>
	/// Вычисляет гиперболический синус данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// в остальных случаях - гиперболический синус данного числа.
	/// </returns>
	public Complex Sinh() => SinhInterface(this);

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
	public static Complex Sinh(Complex value) => SinhInterface(value);

	/// <summary>
	/// Вычисляет квадратный корень данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// в остальных случаях - арифметический квадратный корень данного числа.
	/// </returns>
	public Complex Sqrt() => SqrtInterface(this);

	/// <summary>
	/// Вычисляет квадратный корень указанного числа.
	/// </summary>
	/// <param name="value">Число для извлечения квадратного корня.</param>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности - плюс бесконечность;<br />
	/// в остальных случаях - арифметический квадратный корень <paramref name="value"/>.
	/// </returns>
	public static Complex Sqrt(Complex value) => SqrtInterface(value);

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
	public Complex Square() => SquareInterface(this);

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
	public static Complex Square(Complex value) => SquareInterface(value);

	/// <summary>
	/// Вычисляет тангенс данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// для чисел, модуль которых больше Pi &lt;&lt; MantissaLength + 1 - неопределенность;<br />
	/// в остальных случаях - тангенс данного числа.
	/// </returns>
	public Complex Tan() => TanInterface(this);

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
	public static Complex Tan(Complex value) => TanInterface(value);

	/// <summary>
	/// Вычисляет гиперболический тангенс данного числа.
	/// </summary>
	/// <returns>
	/// Для нуля - ноль;<br />
	/// для плюс бесконечности, минус бесконечности и неопределенности - неопределенность;<br />
	/// в остальных случаях - гиперболический тангенс данного числа.
	/// </returns>
	public Complex Tanh() => TanhInterface(this);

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
	public static Complex Tanh(Complex value) => TanhInterface(value);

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
		var bytes = GC.AllocateUninitializedArray<byte>(sizeof(double) << 1);
		if (order < 0 && TryWriteLittleEndian(bytes, out var bytesWritten) && bytesWritten == bytes.Length)
			return bytes;
		else if (order > 0 && TryWriteBigEndian(bytes, out bytesWritten) && bytesWritten == bytes.Length)
			return bytes;
		else
			throw new InvalidOperationException("Ошибка, не удалось преобразовать в массив байт.");
	}

	public override string ToString() => ((IComplexNumber<double, Complex>)this).ToStringInterface();
	public string ToString(IFormatProvider? formatProvider) =>
		((IComplexNumber<double, Complex>)this).ToStringInterface(formatProvider);
	public string ToString(string? format) => ((IComplexNumber<double, Complex>)this).ToStringInterface(format);
	public string ToString(string? format, IFormatProvider? formatProvider) =>
		((IComplexNumber<double, Complex>)this).ToStringInterface(format, formatProvider);

	public static bool TryConvertFromChecked<TOther>(TOther value, [MaybeNullWhen(false)] out Complex result)
		where TOther : INumberBase<TOther> => TryConvertFromTruncating(value, out result);

	public static bool TryConvertFromSaturating<TOther>(TOther value, [MaybeNullWhen(false)] out Complex result)
		where TOther : INumberBase<TOther> => TryConvertFromTruncating(value, out result);

	public static bool TryConvertFromTruncating<TOther>(TOther value, [MaybeNullWhen(false)] out Complex result)
		where TOther : INumberBase<TOther>
	{
		result = value switch
		{
			byte n => new(n, 0),
			short n => new(n, 0),
			ushort n => new(n, 0),
			int n => new(n, 0),
			uint n => new(n, 0),
			long n => new(n, 0),
			ulong n => new(n, 0),
			MpzT n => new((double)n, 0),
			MpuT n => new((double)n, 0),
			float r => new(r, 0),
			double r => new(r, 0),
			decimal r => r.ToReal(),
			UnsignedLongReal r => new((double)r, 0),
			UnsignedLongDecimal r => LongReal.TryConvertFromTruncating(r, out var r2) ? new((double)r2, 0) : default,
			LongReal r => new((double)r, 0),
			LongDecimal r => LongReal.TryConvertFromTruncating(r, out var r2) ? new((double)r2, 0) : default,
			System.Numerics.Complex c => c,
			Complex c => c,
			string s => TryParse(s, out var c) ? c : default,
			_ => default,
		};
		return value == default || value.Equals(0) || result != default;
	}

	public static bool TryConvertToChecked<TOther>(Complex value, [MaybeNullWhen(false)] out TOther result)
		where TOther : INumberBase<TOther> => TryConvertToTruncating(value, out result);
	public static bool TryConvertToSaturating<TOther>(Complex value, [MaybeNullWhen(false)] out TOther result)
		where TOther : INumberBase<TOther> => TryConvertToTruncating(value, out result);

	public static bool TryConvertToTruncating<TOther>(Complex value, [MaybeNullWhen(false)] out TOther result)
		where TOther : INumberBase<TOther>
	{
		if (typeof(TOther) == typeof(Complex) && value is TOther c)
		{
			result = c;
			return true;
		}
		else if (typeof(TOther) == typeof(Deccomplex) && (Deccomplex)(LongDeccomplex)value is TOther mc)
		{
			result = mc;
			return true;
		}
		else if (typeof(TOther) == typeof(LongComplex) && (LongComplex)value is TOther lc)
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
	public static bool TryParse(ReadOnlySpan<char> s, [MaybeNullWhen(false)] out Complex result) =>
		TryParse(s, NumberStyles.None, null, out result);
	public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out Complex result) =>
		TryParse(s, NumberStyles.None, provider, out result);

	public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider,
		[MaybeNullWhen(false)] out Complex result)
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
	public static bool TryParse([NotNullWhen(true)] string? s, [MaybeNullWhen(false)] out Complex result) =>
		TryParse(s.AsSpan(), NumberStyles.None, null, out result);
	public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider,
		[MaybeNullWhen(false)] out Complex result) => TryParse(s.AsSpan(), NumberStyles.None, provider, out result);
	public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider,
		[MaybeNullWhen(false)] out Complex result) => TryParse(s.AsSpan(), style, provider, out result);

	/// <inheritdoc cref="IBinaryInteger{TSelf}.TryWriteBigEndian"/>
	/// <remarks>
	/// В данном типе этот метод и <see cref="TryWriteLittleEndian"/> эквивалентны, оба оставлены только для унификации.
	/// </remarks>
	public bool TryWriteBigEndian(Span<byte> destination, out int bytesWritten) =>
		TryWriteLittleEndian(destination, out bytesWritten);

	/// <inheritdoc cref="IBinaryInteger{TSelf}.TryWriteLittleEndian"/>
	/// <remarks>
	/// В данном типе этот метод и <see cref="TryWriteBigEndian"/> эквивалентны, оба оставлены только для унификации.
	/// </remarks>
	public bool TryWriteLittleEndian(Span<byte> destination, out int bytesWritten)
	{
		if (destination.Length >= sizeof(double) << 1 && BitConverter.TryWriteBytes(destination[..sizeof(double)], Real)
			&& BitConverter.TryWriteBytes(destination[sizeof(double)..], Imaginary))
		{
			bytesWritten = sizeof(double) << 1;
			return true;
		}
		bytesWritten = 0;
		return false;
	}

	public static implicit operator Complex(double value) => new(value, 0d);
	public static implicit operator Complex(System.Numerics.Complex value) => new(value.Real, value.Imaginary);
	public static explicit operator System.Numerics.Complex(Complex value) => new(value.Real, value.Imaginary);

	public static Complex operator +(Complex value) => value;
	public static Complex operator -(Complex value) => -(IComplexNumber<double, Complex>)value;
	/// <inheritdoc cref="operator +(Complex, Complex)"/>
	public static Complex operator +(double left, Complex right) => right + left;
	/// <inheritdoc cref="operator +(Complex, Complex)"/>
	public static Complex operator +(Complex left, double right) =>
		new(left.Real + right, left.Imaginary);
	/// <inheritdoc cref="operator +(Complex, Complex)"/>
	public static LongComplex operator +(LongReal left, Complex right) => right + left;
	/// <inheritdoc cref="operator +(Complex, Complex)"/>
	public static LongComplex operator +(Complex left, LongReal right) =>
		new(left.Real + right, left.Imaginary);
	/// <inheritdoc cref="operator +(Complex, Complex)"/>
	public static LongDeccomplex operator +(LongDecimal left, Complex right) => right + left;
	/// <inheritdoc cref="operator +(Complex, Complex)"/>
	public static LongDeccomplex operator +(Complex left, LongDecimal right) =>
		new(left.Real + right, left.Imaginary);
	public static Complex operator +(Complex left, Complex right) => (IComplexNumber<double, Complex>)left + right;
	/// <inheritdoc cref="operator -(Complex, Complex)"/>
	public static Complex operator -(double left, Complex right) => -(right - left);
	/// <inheritdoc cref="operator -(Complex, Complex)"/>
	public static Complex operator -(Complex left, double right) =>
		new(left.Real - right, left.Imaginary);
	/// <inheritdoc cref="operator -(Complex, Complex)"/>
	public static LongComplex operator -(LongReal left, Complex right) => -(right - left);
	/// <inheritdoc cref="operator -(Complex, Complex)"/>
	public static LongComplex operator -(Complex left, LongReal right) =>
		new(left.Real - right, left.Imaginary);
	/// <inheritdoc cref="operator -(Complex, Complex)"/>
	public static LongDeccomplex operator -(LongDecimal left, Complex right) => -(right - left);
	/// <inheritdoc cref="operator -(Complex, Complex)"/>
	public static LongDeccomplex operator -(Complex left, LongDecimal right) =>
		new(left.Real - right, left.Imaginary);
	public static Complex operator -(Complex left, Complex right) => (IComplexNumber<double, Complex>)left - right;
	/// <inheritdoc cref="operator *(Complex, Complex)"/>
	public static Complex operator *(double left, Complex right) => right * left;
	/// <inheritdoc cref="operator *(Complex, Complex)"/>
	public static Complex operator *(Complex left, double right) =>
		new(double.IsNaN(left.Imaginary) ? double.NaN : left.Real * right,
		double.IsNaN(left.Real) ? double.NaN : left.Imaginary * right);
	/// <inheritdoc cref="operator *(Complex, Complex)"/>
	public static LongComplex operator *(LongReal left, Complex right) => right * left;
	/// <inheritdoc cref="operator *(Complex, Complex)"/>
	public static LongComplex operator *(Complex left, LongReal right) =>
		new(double.IsNaN(left.Imaginary) ? LongReal.NaN : left.Real * right,
		double.IsNaN(left.Real) ? LongReal.NaN : left.Imaginary * right);
	/// <inheritdoc cref="operator *(Complex, Complex)"/>
	public static LongDeccomplex operator *(LongDecimal left, Complex right) => right * left;
	/// <inheritdoc cref="operator *(Complex, Complex)"/>
	public static LongDeccomplex operator *(Complex left, LongDecimal right) =>
		new(double.IsNaN(left.Imaginary) ? LongDecimal.NaN : left.Real * right,
		double.IsNaN(left.Real) ? LongDecimal.NaN : left.Imaginary * right);
	public static Complex operator *(Complex left, Complex right) => (IComplexNumber<double, Complex>)left * right;
	/// <inheritdoc cref="operator /(Complex, Complex)"/>
	public static Complex operator /(double left, Complex right) => (Complex)left / right;
	/// <inheritdoc cref="operator /(Complex, Complex)"/>
	public static Complex operator /(Complex left, double right) =>
		new(double.IsNaN(left.Imaginary) ? double.NaN : left.Real / right,
		double.IsNaN(left.Real) ? double.NaN : left.Imaginary / right);
	/// <inheritdoc cref="operator /(Complex, Complex)"/>
	public static LongComplex operator /(LongReal left, Complex right) => (LongComplex)left / right;
	/// <inheritdoc cref="operator /(Complex, Complex)"/>
	public static LongComplex operator /(Complex left, LongReal right) =>
		new(double.IsNaN(left.Imaginary) ? LongReal.NaN : left.Real / right,
		double.IsNaN(left.Real) ? LongReal.NaN : left.Imaginary / right);
	/// <inheritdoc cref="operator /(Complex, Complex)"/>
	public static LongDeccomplex operator /(LongDecimal left, Complex right) => (LongDeccomplex)left / right;
	/// <inheritdoc cref="operator /(Complex, Complex)"/>
	public static LongDeccomplex operator /(Complex left, LongDecimal right) =>
		new(double.IsNaN(left.Imaginary) ? LongDecimal.NaN : left.Real / right,
		double.IsNaN(left.Real) ? LongDecimal.NaN : left.Imaginary / right);
	public static Complex operator /(Complex left, Complex right) => (IComplexNumber<double, Complex>)left / right;
	static Complex IModulusOperators<Complex, Complex, Complex>.operator %(Complex left, Complex right) =>
		throw new NotSupportedException("Ошибка, остаток от деления не определен для комплексных чисел.");
	/// <inheritdoc cref="IShiftOperators{TSelf, int, TSelf}.operator {{"/>
	public static Complex operator <<(Complex x, int shiftAmount) => x * Math.Shift(1d, shiftAmount);
	/// <inheritdoc cref="IShiftOperators{TSelf, int, TSelf}.operator }}"/>
	public static Complex operator >>(Complex x, int shiftAmount) => x * Math.Shift(1d, -shiftAmount);
	public static Complex operator ++(Complex value) => new(value.Real + 1d, value.Imaginary);
	public static Complex operator --(Complex value) => new(value.Real - 1d, value.Imaginary);
	/// <inheritdoc cref="operator ==(Complex, Complex)"/>
	public static bool operator ==(double left, Complex right) => right == left;
	/// <inheritdoc cref="operator ==(Complex, Complex)"/>
	public static bool operator ==(Complex left, double right) =>
		left.Real == right && left.Imaginary == 0d;
	/// <inheritdoc cref="operator ==(Complex, Complex)"/>
	public static bool operator ==(LongReal left, Complex right) => right == left;
	/// <inheritdoc cref="operator ==(Complex, Complex)"/>
	public static bool operator ==(Complex left, LongReal right) =>
		left.Real == right && left.Imaginary == 0d;
	/// <inheritdoc cref="operator ==(Complex, Complex)"/>
	public static bool operator ==(LongDecimal left, Complex right) => right == left;
	/// <inheritdoc cref="operator ==(Complex, Complex)"/>
	public static bool operator ==(Complex left, LongDecimal right) =>
		left.Real == right && left.Imaginary == 0d;
	/// <inheritdoc cref="IEqualityOperators{Complex, Complex, bool}.operator =="/>
	public static bool operator ==(Complex left, Complex right) => left.Real == right.Real && left.Imaginary == right.Imaginary;
	/// <inheritdoc cref="operator !=(Complex, Complex)"/>
	public static bool operator !=(double left, Complex right) => right != left;
	/// <inheritdoc cref="operator !=(Complex, Complex)"/>
	public static bool operator !=(Complex left, double right) =>
		left.Real != right || left.Imaginary != 0d;
	/// <inheritdoc cref="operator !=(Complex, Complex)"/>
	public static bool operator !=(LongReal left, Complex right) => right != left;
	/// <inheritdoc cref="operator !=(Complex, Complex)"/>
	public static bool operator !=(Complex left, LongReal right) =>
		left.Real != right || left.Imaginary != 0d;
	/// <inheritdoc cref="operator !=(Complex, Complex)"/>
	public static bool operator !=(LongDecimal left, Complex right) => right != left;
	/// <inheritdoc cref="operator !=(Complex, Complex)"/>
	public static bool operator !=(Complex left, LongDecimal right) =>
		left.Real != right || left.Imaginary != 0d;
	/// <inheritdoc cref="IEqualityOperators{Complex, Complex, bool}.operator !="/>
	public static bool operator !=(Complex left, Complex right) => left.Real != right.Real || left.Imaginary != right.Imaginary;
#pragma warning restore S1244
#pragma warning disable S3877
	static bool IComparisonOperators<Complex, Complex, bool>.operator >=(Complex left, Complex right) =>
		throw new NotSupportedException(NoComparisons);
	static bool IComparisonOperators<Complex, Complex, bool>.operator <=(Complex left, Complex right) =>
		throw new NotSupportedException(NoComparisons);
	static bool IComparisonOperators<Complex, Complex, bool>.operator >(Complex left, Complex right) =>
		throw new NotSupportedException(NoComparisons);
	static bool IComparisonOperators<Complex, Complex, bool>.operator <(Complex left, Complex right) =>
		throw new NotSupportedException(NoComparisons);
#pragma warning restore S3877
#pragma warning restore IDE0079 // Удалить ненужное подавление
}