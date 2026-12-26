/*
	Copyright 2010 Sergey Bochkanov.

	The X-MPIR is free software; you can redistribute it and/or modify
	it under the terms of the GNU Lesser General Public License as published by
	the Free Software Foundation; either version 3 of the License, or (at your
	option) any later version.

	The X-MPIR is distributed in the hope that it will be useful, but
	WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY
	or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Lesser General Public
	License for more details.

	You should have received a copy of the GNU Lesser General Public License
	along with the X-MPIR; see the file COPYING.LIB.  If not, write to
	the Free Software Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston,
	MA 02110-1301, USA.
*/

/*
Modifications by John Reynolds, to provide disposal of unmanaged resources,
binary import/export functions etc.
*/

// Disable warning about missing XML comments.

namespace NStar.Mpir;

public static partial class Mpir
{
	// <dummy> makes sure that <hxmpir> is initialized before it's used in the
	// field assignments later in this file. hxmpir is declared in xmpir.cs,
	// making sure it's initialized before it's used in that file.
	// So, regardless of whether the CLR initializes the static fields of
	// mpir.cs or xmpir.cs first, <hxmpir> should always be initialized first.
#pragma warning disable IDE0079 // Удалить ненужное подавление
#pragma warning disable S1144
	private static readonly nint dummy = InitializeHxmpir();
#pragma warning restore S1144
#pragma warning restore IDE0079 // Удалить ненужное подавление

	private static nint InitializeHxmpir()
	{
		if (hxmpir == nint.Zero)
			hxmpir = LoadLibrarySafe(GetXMPIRLibraryPath());
		return hxmpir;
	}

	#region Static MpzT functions.

	#endregion

	#region Wrappers for dynamic loading functions

	public static string GetOSString()
	{
		if (Path.DirectorySeparatorChar == '/')
			return "linux";
		return "windows";
	}
	public static string LocateLibrary(string name)
	{
		//
		// try to locate file using one of two methods:
		// * GetExecutingAssembly().CodeBase property for assemblies NOT in the GAC
		// * GetEntryAssembly().CodeBase property (if previous attempt failed)
		//
		var libpath = "";
		if (AppContext.BaseDirectory != "")
		{
			var codeBase = AppContext.BaseDirectory;
			var uri = new UriBuilder(codeBase);
			var path = Uri.UnescapeDataString(uri.Path);
			libpath = Path.GetDirectoryName(path) ?? "";
			if (!File.Exists(Path.Combine(libpath, name)))
				libpath = "";
			if (File.Exists(Path.Combine(path, name)))
				libpath = path;
		}
		if (libpath == "")
			throw new FileNotFoundException("MPIR: can't determine path to the " + name);
		return Path.Combine(libpath, name);
	}
	public static string GetXMPIRLibraryPath()
	{
		var os = GetOSString();
		var libname = "";
		if (os == "linux")
			libname = "xmpir.so";
		if (os == "windows")
			libname = "xmpir" + (nint.Size * 8).ToString() + ".dll";
		if (libname == "")
			throw new PlatformNotSupportedException("MPIR: unknown OS - '" + os + "'");
		return LocateLibrary(libname);
	}
	private static void HandleError(int ErrorCode)
	{
		if (ErrorCode == 1)
			throw new OutOfMemoryException("MPIR: out of memory!");
		if (ErrorCode == 2)
			throw new DivideByZeroException("MPIR: division by zero!");
		if (ErrorCode == 3)
			throw new InvalidOperationException("MPIR: 64-bit index in 32-bit mode!");
		throw new InvalidOperationException("MPIR: unknown error!");
	}

	private static nint LoadLibrarySafe(string name)
	{
		var hResult = MpirDynamicLoader.LoadLibrarySafe(name);
		if (hResult.Equals(nint.Zero))
			throw new DllNotFoundException("MPIR: unable to dlopen('" + name + "')");
		return hResult;
	}
	private static nint GetProcAddressSafe(nint hLib, string name)
	{
		var hResult = MpirDynamicLoader.GetProcAddressSafe(hLib, name);
		if (hResult.Equals(nint.Zero))
			throw new DllNotFoundException("MPIR: unable to dlsym('" + name + "')");
		return hResult;
	}

	#endregion

	//
	// memory management functions
	//
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int __xmpir_malloc(out nint p, int size);
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int __xmpir_free(nint p);
	private static readonly nint __ptr__xmpir_malloc = GetProcAddressSafe(hxmpir, "xmpir_malloc");
	private static readonly nint __ptr__xmpir_free = GetProcAddressSafe(hxmpir, "xmpir_free");
	private static readonly __xmpir_malloc xmpir_malloc = Marshal.GetDelegateForFunctionPointer<__xmpir_malloc>(__ptr__xmpir_malloc);
	private static readonly __xmpir_free xmpir_free = Marshal.GetDelegateForFunctionPointer<__xmpir_free>(__ptr__xmpir_free);

	#region Import and export functions

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private unsafe delegate void __Mpir_internal_mpz_import(nint rop, uint count, int order, uint size, int endian, uint nails, void* op);
	private static readonly nint __ptr__Mpir_internal_mpz_import = GetProcAddressSafe(hxmpir, "Mpir_internal_mpz_import");
	private static readonly __Mpir_internal_mpz_import Mpir_internal_mpz_import = Marshal.GetDelegateForFunctionPointer<__Mpir_internal_mpz_import>(__ptr__Mpir_internal_mpz_import);
	public static unsafe void MpirMpzImport(MpzT rop, uint count, int order, uint size, int endian, uint nails, ReadOnlySpan<byte> op)
	{
		fixed (void* srcPtr = op)
		{
			Mpir_internal_mpz_import(rop.val, count, order, size, endian, nails, srcPtr);
		}
	}
	public static unsafe void MpirMpzImportByOffset(MpzT rop, int startOffset, int endOffset, int order, uint size, int endian, uint nails, ReadOnlySpan<byte> op)
	{
		fixed (byte* srcPtr = op)
		{
			Mpir_internal_mpz_import(rop.val, (uint)(endOffset - startOffset + 1), order, size, endian, nails, srcPtr + startOffset);
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private unsafe delegate nint __Mpir_internal_mpz_export(void* rop, uint* countp, int order, uint size, int endian, uint nails, nint op);
	private static readonly nint __ptr__Mpir_internal_mpz_export = GetProcAddressSafe(hxmpir, "Mpir_internal_mpz_export");
	private static readonly __Mpir_internal_mpz_export Mpir_internal_mpz_export = Marshal.GetDelegateForFunctionPointer<__Mpir_internal_mpz_export>(__ptr__Mpir_internal_mpz_export);
	public static unsafe byte[] MpirMpzExport(int order, uint size, int endian, uint nails, MpzT op)
	{
		var negative = MpzCmpSi(op, 0) < 0;
		if (negative)
			op += One << (op.BitLength + 7) / 8 * 8;
		var bufSize = (int)Min(MpzSizeinbase(op, 256), 2147483647);
		var destBuf = new byte[bufSize];
		fixed (void* destPtr = destBuf)
		{
			// null countp argument, because we already know how large the result will be.
			Mpir_internal_mpz_export(destPtr, null, order, size, endian, nails, op.val);
		}
		if (order == 1)
			return destBuf[(Index)0] < 128 || negative ? destBuf : [0, .. destBuf];
		else
			return destBuf[^1] < 128 || negative ? destBuf : [.. destBuf, 0];
	}
	#endregion
}
