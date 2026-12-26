using NStar.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text;
using G = System.Collections.Generic;
using String = NStar.Core.String;

namespace NStar.EasyEvalLib;

public static class EasyEval
{
	public static void CompileAndExecute(String sourceCode, G.IEnumerable<String> extraAssemblies,
		string[] args, out string errors) => Execute(Compile(sourceCode, extraAssemblies, out errors), args);

	public static Assembly? CompileAndGetAssembly(String sourceCode, G.IEnumerable<String> extraAssemblies,
		out string errors) => GetAssembly(Compile(sourceCode, extraAssemblies, out errors));

	public static dynamic? Eval(String sourceCode, G.IEnumerable<String>? extraAssemblies = null,
		G.IEnumerable<String>? extraUsings = null, params dynamic?[] args)
	{
		var assembly = CompileAndGetAssembly(((String)@"using NStar.BufferLib;
using NStar.Core;
using NStar.Dictionaries;
using NStar.ExtraHS;
using NStar.ExtraReplacing;
using NStar.ExtLinq;
using NStar.MathLib;
using NStar.Mpir;
using NStar.RemoveDoubles;
using NStar.SumCollections;
using System;
using System.Dynamic;
using System.Threading;
using System.Threading.Tasks;
using G = System.Collections.Generic;
using static NStar.Core.Extents;
using static System.Math;
using String = NStar.Core.String;
").AddRange(String.Join(Environment.NewLine, extraUsings?.ToArray(x => ((String)"using ").AddRange(x).Add(';')) ?? []))
.AddRange(@"
namespace MyProject;
public static class Program
{
public static dynamic? F(params dynamic?[] args)
{
").AddRange(sourceCode).AddRange(@"
return null;
}

public static void Main()
{
}
}
"), new ListHashSet<String>().UnionWith(extraAssemblies ?? []), out var errors);
		if (errors != "Compilation done without any error.")
			throw new EvaluationFailedException();
		return assembly?.GetType("MyProject.Program")?.GetMethod("F")?.Invoke(null, [args]) ?? null;
	}

	public static byte[]? Compile(String sourceCode, G.IEnumerable<String> extraAssemblies, out string errors)
	{
		using var peStream = new MemoryStream();
		var sb = new StringBuilder();
		var sw = new StringWriter(sb);
		var result = GenerateCode(sourceCode, extraAssemblies).Emit(peStream);
		if (!result.Success)
		{
			sw?.WriteLine("Compilation done with error.");
			var failures = result.Diagnostics.Filter(diagnostic => diagnostic.IsWarningAsError
			|| diagnostic.Severity == DiagnosticSeverity.Error);
			foreach (var diagnostic in failures)
			{
				sw?.WriteLine("{0}: {1}", diagnostic.Id, diagnostic.GetMessage());
			}
			errors = sb.ToString();
			return null;
		}
		sw?.WriteLine("Compilation done without any error.");
		peStream.Seek(0, SeekOrigin.Begin);
		errors = sb.ToString();
		return peStream.ToArray();
	}

	private static CSharpCompilation GenerateCode(String sourceCode, G.IEnumerable<String> extraAssemblies)
	{
		var codeString = SourceText.From(sourceCode.ToString());
		var options = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.Latest);
		var parsedSyntaxTree = SyntaxFactory.ParseSyntaxTree(codeString, options);
		var references = GetAllAssemblies(extraAssemblies).ToList(x =>
			MetadataReference.CreateFromFile(Assembly.Load(x.Replace(".dll", []).ToString()).Location));
		return CSharpCompilation.Create("MyProject.dll",
			[parsedSyntaxTree],
			references: references,
			options: new(OutputKind.ConsoleApplication,
				optimizationLevel: OptimizationLevel.Release,
				assemblyIdentityComparer: DesktopAssemblyIdentityComparer.Default));
	}

	public static ListHashSet<String> GetAllAssemblies(G.IEnumerable<String> extraAssemblies) =>
		new ListHashSet<String>("mscorlib", "netstandard", "Microsoft.CSharp",
		"NStar.BufferLib", "NStar.Core", "NStar.Dictionaries",
		"NStar.ExtraReplacing", "NStar.ExtLinq", "NStar.MathLib", "NStar.MathLib.Extras",
		"NStar.Mpir", "NStar.ParallelHS", "NStar.RemoveDoubles",
		"NStar.SumCollections", "System", "System.Console", "System.Core", "System.Linq.Expressions",
		"System.Private.CoreLib", "System.Runtime")
		.UnionWith(extraAssemblies);

	public static void Execute(byte[]? compiledAssembly, string[] args)
	{
		if (compiledAssembly is null)
			return;
		LoadAndExecute(compiledAssembly, args);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void LoadAndExecute(byte[]? compiledAssembly, string[] args)
	{
		var assembly = GetAssembly(compiledAssembly);
		var entry = assembly?.EntryPoint;
		if (entry is null)
			return;
		else if (entry.GetParameters().Length == 0)
			entry.Invoke(null, null);
		else
			entry.Invoke(null, [args]);
	}

	public static Assembly? GetAssembly(byte[]? compiledAssembly)
	{
		if (compiledAssembly is null)
			return null;
		using var asm = new MemoryStream(compiledAssembly);
		var assemblyLoadContext = new SimpleUnloadableAssemblyLoadContext();
		return assemblyLoadContext.LoadFromStream(asm);
	}
}

public class EvaluationFailedException(string? message, Exception? innerException) : Exception(message, innerException)
{
	public EvaluationFailedException() : this("Unable to evaluate this expression due to compile errors.") { }
	public EvaluationFailedException(string? message) : this(message, null) { }
}

internal class SimpleUnloadableAssemblyLoadContext : AssemblyLoadContext
{
	public SimpleUnloadableAssemblyLoadContext() : base() { }

	protected override Assembly? Load(AssemblyName assemblyName) => null;
}
