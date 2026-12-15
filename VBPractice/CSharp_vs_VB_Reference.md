# C# vs VB.NET — Complete Keyword & Concept Comparison (Basic to Advanced)

A complete side-by-side reference mapping C# keywords, operators, syntax, OOP, generics, LINQ, events, async, and .NET idioms to VB.NET.

---

## Table of Contents
1. [Core Syntax, Comments & Compiler Options](#1-core-syntax-comments--compiler-options)
2. [Program Structure & Namespaces](#2-program-structure--namespaces)
3. [Primitive Data Types & Literals](#3-primitive-data-types--literals)
4. [Variables, Constants, Tuples & Anonymous Types](#4-variables-constants-tuples--anonymous-types)
5. [Arrays & Collections](#5-arrays--collections)
6. [Operators (All Categories)](#6-operators-all-categories)
7. [Conditionals & Loops](#7-conditionals--loops)
8. [Methods, Parameters & Lambdas](#8-methods-parameters--lambdas)
9. [OOP: Classes, Structs, Enums, Inheritance & Polymorphism](#9-oop-classes-structs-enums-inheritance--polymorphism)
10. [Properties, Indexers & Operator Overloading](#10-properties-indexers--operator-overloading)
11. [Generics & Variance](#11-generics--variance)
12. [Type Casting, Conversions & Type Checks](#12-type-casting-conversions--type-checks)
13. [Exception Handling, Resource Cleanup & Threading](#13-exception-handling-resource-cleanup--threading)
14. [Delegates, Events & Handles](#14-delegates-events--handles)
15. [Async / Await & Iterators (Yield)](#15-async--await--iterators-yield)
16. [LINQ (Method & Query Syntax)](#16-linq-method--query-syntax)
17. [Attributes, Reflection & P/Invoke](#17-attributes-reflection--pinvoke)
18. [Preprocessor Directives](#18-preprocessor-directives)
19. [VB.NET-Only Features vs C#-Only Features](#19-vbnet-only-features-vs-c-only-features)

---

## 1. Core Syntax, Comments & Compiler Options

| Concept | C# | VB.NET | Notes |
|---|---|---|---|
| Case sensitivity | Case-sensitive (`x` != `X`) | Case-insensitive (`x` = `X`) | VB IDE auto-formats casing |
| Statement terminator | `;` | Newline | Multiple statements on one line use `:` (`Dim a = 1 : Dim b = 2`) |
| Code blocks | `{ ... }` | `Keyword ... End Keyword` | e.g., `If ... End If`, `Sub ... End Sub`, `Class ... End Class` |
| Line continuation | Automatic | Automatic after `.` `,` `(` `+` `&` `=`, or explicit `_` | Older VB required ` _` at line ends |
| Single-line comment | `// comment` | `' comment` (or `REM comment`) | Never use `'a'` for char literals in VB |
| Multi-line comment | `/* ... */` | *None* | Prefix each line with `'` (`Ctrl+K, Ctrl+C` in VS) |
| XML doc comment | `/// <summary>` | `''' <summary>` | Identical XML tags |
| Require variable declaration | Always enforced | `Option Explicit On` | On by default; always keep `On` |
| Strict type checking | Always enforced | `Option Strict On` | Prevents silent narrowing/late binding (recommended) |
| Type inference (`var`) | Always enabled | `Option Infer On` | Enables `Dim x = 5` |
| String comparison mode | Ordinal by default | `Option Compare Binary` / `Text` | `Binary` = case-sensitive; `Text` = case-insensitive |

---

## 2. Program Structure & Namespaces

| Concept | C# | VB.NET | Notes |
|---|---|---|---|
| Import namespace | `using System;` | `Imports System` | Top of file |
| Namespace alias | `using IO = System.IO;` | `Imports IO = System.IO` | Same |
| Static import | `using static System.Math;` | `Imports System.Math` | `Imports` works for both namespaces and classes/modules |
| Global using | `global using System;` | Project-level `<Import>` in `.vbproj` | Configured in project properties / `.vbproj` |
| Declare namespace | `namespace App.Core { }` | `Namespace App.Core ... End Namespace` | VB projects also have a `RootNamespace` prepended automatically |
| Static utility class | `static class Helpers { }` | `Module Helpers ... End Module` | Members of a `Module` are implicitly `Shared` and accessible without qualifying the module name |
| Entry point | `static void Main(string[] args)` | `Sub Main(args As String())` | Can also return `Integer` (`Function Main(...) As Integer`) |
| Async entry point | `static async Task Main()` | `Sub Main()` calling `RunAsync().GetAwaiter().GetResult()` | VB.NET `Main` cannot be `Async` directly |

---

## 3. Primitive Data Types & Literals

| C# Keyword | VB.NET Keyword | .NET Type | Literal Example in VB.NET |
|---|---|---|---|
| `sbyte` | `SByte` | `System.SByte` | `Dim a As SByte = -10` |
| `byte` | `Byte` | `System.Byte` | `Dim b As Byte = 255` |
| `short` | `Short` | `System.Int16` | `Dim s As Short = 100S` |
| `ushort` | `UShort` | `System.UInt16` | `Dim us As UShort = 100US` |
| `int` | `Integer` | `System.Int32` | `Dim i As Integer = 42` |
| `uint` | `UInteger` | `System.UInt32` | `Dim ui As UInteger = 42UI` |
| `long` | `Long` | `System.Int64` | `Dim l As Long = 42L` |
| `ulong` | `ULong` | `System.UInt64` | `Dim ul As ULong = 42UL` |
| `float` | `Single` | `System.Single` | `Dim f As Single = 3.14F` |
| `double` | `Double` | `System.Double` | `Dim d As Double = 3.14R` (or `3.14`) |
| `decimal` | `Decimal` | `System.Decimal` | `Dim m As Decimal = 19.99D` |
| `bool` | `Boolean` | `System.Boolean` | `True` / `False` |
| `char` | `Char` | `System.Char` | `"A"c` |
| `string` | `String` | `System.String` | `"Hello"` |
| `object` | `Object` | `System.Object` | Any reference or boxed value |
| `DateTime` | `Date` (or `DateTime`) | `System.DateTime` | `#12/31/2026 11:30:00 PM#` |
| `nint` / `nuint` | `IntPtr` / `UIntPtr` | `System.IntPtr` / `UIntPtr` | Platform pointer-sized integers |
| Hex / Binary / Octal | `0xFF` / `0b1010` / *(none)* | `&HFF` / `&B1010` / `&O77` | Digit separator `_` works too: `1_000_000` |
| Nullable value type | `int?` | `Integer?` or `Nullable(Of Integer)` | `Dim age As Integer? = Nothing` |

---

## 4. Variables, Constants, Tuples & Anonymous Types

| Concept | C# | VB.NET | Notes |
|---|---|---|---|
| Local variable | `int x = 5;` | `Dim x As Integer = 5` | `Dim` = Dimension |
| Type inference | `var x = "hi";` | `Dim x = "hi"` | Requires `Option Infer On` |
| Shorthand instantiation | `User u = new User();` | `Dim u As New User()` | Same as `Dim u As User = New User()` |
| Compile-time constant | `const int Max = 10;` | `Const Max As Integer = 10` | Same rules |
| Read-only field | `readonly int _id;` | `ReadOnly _id As Integer` | Assigned at declaration or in `Sub New` |
| Static local variable (persists across calls!) | *Not supported* | `Static count As Integer = 0` | Inside a `Sub`/`Function`, remembers value between calls |
| Null / default value | `null` / `default(T)` | `Nothing` | `Nothing` = `null` for reference types AND `default(T)` for value types (`Integer = Nothing` is `0`)! |
| ValueTuple | `(int Id, string Name) t = (1, "A");` | `Dim t As (Id As Integer, Name As String) = (1, "A")` | Accessed via `t.Id`, `t.Name` |
| Tuple deconstruction | `var (id, name) = GetPair();` | *Not directly supported* | Receive tuple `Dim p = GetPair()` and read `p.Item1`, `p.Item2` |
| Anonymous type | `new { Id = 1, Name = "A" }` | `New With {.Id = 1, .Name = "A"}` | Add `Key` for immutable hash/equality properties: `New With {Key .Id = 1, .Name = "A"}` |

---

## 5. Arrays & Collections

> **Critical VB.NET Array Rule:** `Dim arr(4) As Integer` creates an array with **upper bound `4`** — meaning **5 elements** (`0, 1, 2, 3, 4`), whereas C# `new int[4]` has **4 elements** (`0..3`)!

| Concept | C# | VB.NET | Notes |
|---|---|---|---|
| Declare array | `int[] nums;` | `Dim nums As Integer()` or `Dim nums() As Integer` | `()` instead of `[]` |
| Allocate fixed size | `new int[5]` (5 items: `0..4`) | `New Integer(4) {}` (5 items: `0..4`) | Number in VB is **upper bound**, not length! |
| Array literal | `int[] a = { 1, 2, 3 };` | `Dim a As Integer() = {1, 2, 3}` | Also `Dim a = {1, 2, 3}` |
| Empty array | `Array.Empty<int>()` or `new int[0]` | `Array.Empty(Of Integer)()` or `New Integer(-1) {}` | Upper bound `-1` = length `0` |
| 2D Rectangular array | `int[,] grid = new int[3, 4];` | `Dim grid(2, 3) As Integer` | `3 x 4` grid (`0..2`, `0..3`) |
| Jagged array | `int[][] jag = new int[2][];` | `Dim jag(1)() As Integer` | Array of arrays |
| Index element | `nums[0]` | `nums(0)` | Parentheses `()` for all indexing |
| Resize array | `Array.Resize(ref a, 10);` | `ReDim a(9)` / `ReDim Preserve a(9)` | `Preserve` keeps existing elements; without it, array resets |
| Erase/reset array | `a = null;` | `Erase a` | Sets array reference(s) to `Nothing` |
| Generic List | `var list = new List<string> { "A", "B" };` | `Dim list As New List(Of String) From {"A", "B"}` | Uses `(Of T)` and `From { ... }` |
| Dictionary | `new Dictionary<int, string> { [1] = "A" }` | `New Dictionary(Of Integer, String) From {{1, "A"}}` | Access via `dict(1)` |

---

## 6. Operators (All Categories)

### Arithmetic & Assignment
| Meaning | C# | VB.NET | Watch Out |
|---|---|---|---|
| Add / Subtract / Multiply | `+`, `-`, `*` | `+`, `-`, `*` | Same |
| Floating-point division | `(double)5 / 2` | `5 / 2` | VB `/` **always** returns `Double` (`2.5`) even for `Integer`s! |
| Integer division | `5 / 2` (`2`) | `5 \ 2` (`2`) | Backslash `\` truncates toward zero |
| Modulo (remainder) | `10 % 3` | `10 Mod 3` | Keyword `Mod` |
| Exponentiation (power) | `Math.Pow(2, 3)` | `2 ^ 3` | Built-in `^` operator (returns `Double`) |
| Compound assignment | `+=`, `-=`, `*=`, `/=` | `+=`, `-=`, `*=`, `/=`, `\=`, `^=`, `&=` | VB also has `\=`, `^=`, `&=` |
| Increment / Decrement | `i++`, `++i`, `i--`, `--i` | *None* | Use `i += 1` / `i -= 1` |

### Comparison, Logical & Bitwise
| Meaning | C# | VB.NET | Watch Out |
|---|---|---|---|
| Equality (values) | `a == b` | `a = b` | Single `=` for both assignment and comparison |
| Inequality (values) | `a != b` | `a <> b` | Angle brackets `<>` |
| Reference equality | `a == null` / `ReferenceEquals(a, b)` | `a Is Nothing` / `a Is b` | Use `Is` for reference comparison |
| Reference inequality | `a != null` / `!ReferenceEquals(a, b)` | `a IsNot Nothing` / `a IsNot b` | Use `IsNot` |
| Logical AND (short-circuit) | `a && b` | `a AndAlso b` | **Always prefer `AndAlso`** |
| Logical OR (short-circuit) | `a \|\| b` | `a OrElse b` | **Always prefer `OrElse`** |
| Logical NOT | `!flag` | `Not flag` | Keyword `Not` |
| Non-short-circuit AND / OR / XOR | `&`, `\|`, `^` | `And`, `Or`, `Xor` | Evaluates *both* sides on Booleans; bitwise on integers |
| Bitwise NOT (complement) | `~x` | `Not x` | `Not` works for both Boolean and bitwise |
| Bit shift left / right | `x << 2`, `x >> 2` | `x << 2`, `x >> 2` | Same |
| Wildcard pattern match | *None* (use Regex/Contains) | `text Like "A*#[0-9]"` | Built into VB (`*`, `?`, `#`, `[a-z]`, `[!a-z]`) |

### String, Null & Meta Operators
| Meaning | C# | VB.NET | Notes |
|---|---|---|---|
| String concatenation | `a + b` | `a & b` | Prefer `&` (handles non-strings cleanly; `+` can attempt math) |
| String interpolation | `$"Hi {name}, {val:F2}"` | `$"Hi {name}, {val:F2}"` | Same syntax |
| Embedded quote in string | `"Say \"Hi\""` | `"Say ""Hi"""` | Double the quotes `""` |
| Multi-line string | `@"Line 1\nLine 2"` | `"Line 1" & vbCrLf & "Line 2"` or literal newline inside `"..."` | VB string literals can span lines natively |
| Ternary operator | `cond ? a : b` | `If(cond, a, b)` | Short-circuits (avoid legacy `IIf`, which evaluates both!) |
| Null-coalescing | `a ?? b` | `If(a, b)` | 2-argument `If` |
| Null-conditional | `obj?.Prop`, `arr?[0]` | `obj?.Prop`, `arr?(0)` | Same behavior |
| Name of symbol | `nameof(Product.Name)` | `NameOf(Product.Name)` | Same |
| `Type` object (compile-time) | `typeof(Product)` | `GetType(Product)` | Notice `typeof` in C# = `GetType(...)` in VB |
| `Type` object (runtime) | `obj.GetType()` | `obj.GetType()` | Method on `Object` (same in both) |
| Function/Sub pointer | Method group `MyMethod` | `AddressOf MyMethod` | Needed when passing methods to delegates/`AddHandler` |

---

## 7. Conditionals & Loops

| Concept | C# | VB.NET | Notes |
|---|---|---|---|
| If / Else If / Else | `if (...) { } else if (...) { } else { }` | `If ... Then ... ElseIf ... Then ... Else ... End If` | `ElseIf` is one word; single-line `If x > 0 Then DoWork()` needs no `End If` |
| Switch statement | `switch (x) { case 1: ... break; default: ... break; }` | `Select Case x ... Case 1 ... Case Else ... End Select` | No `break` needed; supports `Case 1, 2`, `Case 1 To 10`, `Case Is >= 90` |
| For loop | `for (int i = 0; i < n; i++)` | `For i As Integer = 0 To n - 1` ... `Next` | Upper bound is **inclusive**! Use `Step 2` or `Step -1` |
| Foreach loop | `foreach (var x in items)` | `For Each x In items` ... `Next` | Same |
| While loop | `while (cond) { }` | `While cond` ... `End While` | Or `Do While cond ... Loop` |
| Do-While loop | `do { } while (cond);` | `Do ... Loop While cond` | Also `Do ... Loop Until cond` |
| Break out of loop | `break;` | `Exit For` / `Exit While` / `Exit Do` / `Exit Select` | Explicit block target |
| Continue to next iteration | `continue;` | `Continue For` / `Continue While` / `Continue Do` | Explicit loop target |
| Return early | `return;` / `return val;` | `Return` / `Return val` (also `Exit Sub` / `Exit Function`) | `Return` works in both `Sub` and `Function` |
| Jump label | `goto Label;` / `Label:` | `GoTo Label` / `Label:` | Same (rarely needed) |
| Shorthand object access | *None* | `With obj ... .Prop = 1 ... End With` | Avoids repeating `obj.` |

---

## 8. Methods, Parameters & Lambdas

| Concept | C# | VB.NET | Notes |
|---|---|---|---|
| Void method | `void DoWork()` | `Sub DoWork()` ... `End Sub` | `Sub` = Subroutine |
| Value-returning method | `int Add(int a, int b)` | `Function Add(a As Integer, b As Integer) As Integer` | Return type at end after `As` |
| Pass by value (default) | `(int x)` | `(ByVal x As Integer)` or `(x As Integer)` | `ByVal` is implicit |
| Pass by reference (`ref` / `out`) | `(ref int x)` / `(out int y)` | `(ByRef x As Integer)` | VB uses `ByRef` for both `ref` and `out` |
| Optional parameter | `(int x = 10)` | `(Optional x As Integer = 10)` | Must include `Optional` keyword |
| Variable arg count | `(params string[] items)` | `(ParamArray items As String())` | `ParamArray` keyword |
| Method overloading | Implicit by signature | `Overloads` (optional unless base class requires it) | Good practice with inheritance |
| Extension method | `static void Foo(this string s)` | `<Extension()> Sub Foo(s As String)` inside a `Module` | Requires `Imports System.Runtime.CompilerServices` |
| Value lambda (single-line) | `x => x * 2` | `Function(x) x * 2` | Returns expression result |
| Value lambda (multi-line) | `x => { return x * 2; }` | `Function(x) ... Return x * 2 ... End Function` | Explicit `Return` + `End Function` |
| Action lambda (`void`) | `x => Console.WriteLine(x)` | `Sub(x) Console.WriteLine(x)` | Multi-line uses `Sub(x) ... End Sub` |

---

## 9. OOP: Classes, Structs, Enums, Inheritance & Polymorphism

### Type Declarations & Access Modifiers
| Concept | C# | VB.NET |
|---|---|---|
| Class | `class Foo { }` | `Class Foo ... End Class` |
| Struct (value type) | `struct Point { }` | `Structure Point ... End Structure` |
| Enum | `enum Status { Open = 1 }` | `Enum Status ... Open = 1 ... End Enum` |
| Interface | `interface IRepo { }` | `Interface IRepo ... End Interface` |
| Static class | `static class Util { }` | `Module Util ... End Module` |
| Partial class / method | `partial class Form1` | `Partial Class Form1` / `Partial Private Sub OnInit()` |
| Public / Private / Protected | `public` / `private` / `protected` | `Public` / `Private` / `Protected` |
| Assembly-internal | `internal` | `Friend` |
| Derived or same assembly | `protected internal` | `Protected Friend` |
| Derived *within* same assembly | `private protected` | `Private Protected` |

### Inheritance, Polymorphism & Constructors
| Concept | C# | VB.NET | Notes |
|---|---|---|---|
| Inherit base class | `class Dog : Animal` | `Class Dog` + `Inherits Animal` | Next line inside class |
| Implement interface | `class Dog : IPet` | `Class Dog` + `Implements IPet` | Next line inside class |
| Explicit interface mapping | `void IPet.Play() { }` | `Public Sub Play() Implements IPet.Play` | **Mandatory** `Implements` clause on every implemented member! |
| Constructor | `public Dog() { }` | `Public Sub New()` ... `End Sub` | Always named `New` |
| Static constructor | `static Dog() { }` | `Shared Sub New()` ... `End Sub` | No access modifier |
| Finalizer (destructor) | `~Dog() { }` | `Protected Overrides Sub Finalize()` | Same GC behavior |
| Current instance | `this` | `Me` | Same |
| Base class reference | `base.Speak()` / `base(x)` | `MyBase.Speak()` / `MyBase.New(x)` | Calls base implementation/constructor |
| Call own non-overridden method | *No direct keyword* | `MyClass.Speak()` | Bypasses subclass overrides on `Me` |
| Static member | `static` | `Shared` | Shared across all instances |
| Abstract class / member | `abstract` | `MustInherit` (class) / `MustOverride` (member) | Cannot instantiate `MustInherit` |
| Virtual member | `virtual` | `Overridable` | Can be overridden in derived classes |
| Override member | `override` | `Overrides` | Overrides base member |
| Sealed class | `sealed class` | `NotInheritable Class` | Cannot be inherited |
| Sealed override | `sealed override` | `NotOverridable Overrides` | Stops further overriding |
| Member hiding | `new void Foo()` | `Shadows Sub Foo()` | Hides base member by name |

---

## 10. Properties, Indexers & Operator Overloading

| Concept | C# | VB.NET | Notes |
|---|---|---|---|
| Auto-implemented property | `public int Id { get; set; }` | `Public Property Id As Integer` | Supports default: `= 1` |
| Read-only auto-property | `public int Id { get; }` | `Public ReadOnly Property Id As Integer` | Can be set in `Sub New` |
| Full property | `get { return _x; } set { _x = value; }` | `Property X As Integer ... Get ... End Get ... Set(value As Integer) ... End Set ... End Property` | `ReadOnly` = `Get` only; `WriteOnly` = `Set` only |
| Object initializer | `new User { Id = 1, Name = "A" }` | `New User() With {.Id = 1, .Name = "A"}` | Leading `.` on each property |
| Default indexer | `public string this[int i] { get => ...; }` | `Default Public Property Item(i As Integer) As String` | `Default` keyword enables `obj(0)` |
| Operator overloading | `public static Box operator +(Box a, Box b)` | `Public Shared Operator +(a As Box, b As Box) As Box` | Supports `+`, `-`, `*`, `/`, `\`, `^`, `Mod`, `=`, `<>`, `<`, `>`, `<=`, `>=`, `And`, `Or`, `Xor`, `Not`, `IsTrue`, `IsFalse`, `Like`, `&` |
| Conversion operators | `implicit operator` / `explicit operator` | `Widening Shared Operator CType(...)` / `Narrowing Shared Operator CType(...)` | `Widening` = implicit; `Narrowing` = explicit |

---

## 11. Generics & Variance

| Concept | C# | VB.NET |
|---|---|---|
| Generic class / method | `class Box<T>` / `T Get<T>()` | `Class Box(Of T)` / `Function GetItem(Of T)() As T` |
| Multiple type params | `Dictionary<K, V>` | `Dictionary(Of K, V)` |
| Reference constraint | `where T : class` | `Of T As Class` |
| Value type constraint | `where T : struct` | `Of T As Structure` |
| Parameterless ctor constraint | `where T : new()` | `Of T As New` |
| Base class / interface constraint | `where T : Base, IDisposable` | `Of T As {Base, IDisposable}` |
| Multiple param constraints | `where T : class where U : struct` | `(Of T As Class, U As Structure)` |
| Covariance / Contravariance | `out T` / `in T` | `Of Out T` / `Of In T` |

---

## 12. Type Casting, Conversions & Type Checks

| Concept | C# | VB.NET | Behavior |
|---|---|---|---|
| Type check (`is`) | `if (obj is Product)` | `If TypeOf obj Is Product Then` | Returns `Boolean` |
| Negative type check (`is not`) | `if (obj is not Product)` | `If TypeOf obj IsNot Product Then` | Returns `Boolean` |
| Safe cast (`as`) | `var p = obj as Product;` | `Dim p = TryCast(obj, Product)` | Returns `Nothing` if cast fails (reference types only) |
| Direct cast `(T)obj` | `var p = (Product)obj;` | `Dim p = DirectCast(obj, Product)` | Fast cast using inheritance/interface; throws `InvalidCastException` on failure |
| General conversion | `(int)d` / `Convert.To...` | `CType(expr, TargetType)` | Uses conversion operators/runtime helpers too |
| Shorthand `CType` helpers | *None* | `CBool`, `CByte`, `CChar`, `CDate`, `CDbl`, `CDec`, `CInt`, `CLng`, `CObj`, `CSByte`, `CShort`, `CSng`, `CStr`, `CUInt`, `CULng`, `CUShort` | e.g., `CObj(DBNull.Value)`, `CInt("42")` |

---

## 13. Exception Handling, Resource Cleanup & Threading

| Concept | C# | VB.NET | Notes |
|---|---|---|---|
| Try / Catch / Finally | `try { } catch (SqlException ex) { } finally { }` | `Try ... Catch ex As SqlException ... Finally ... End Try` | Same behavior |
| Exception filter | `catch (Exception ex) when (ex.HResult == ...)` | `Catch ex As Exception When ex.HResult = ...` | Supported in both |
| Throw / Rethrow | `throw new Exception();` / `throw;` | `Throw New Exception()` / `Throw` | Bare `Throw` preserves stack trace |
| Using statement | `using (var c = new SqlConnection()) { }` | `Using c As New SqlConnection() ... End Using` | Can stack with commas: `Using a As ..., b As ...` |
| Thread lock | `lock (syncObj) { }` | `SyncLock syncObj ... End SyncLock` | Wraps `Monitor.Enter` / `Monitor.Exit` |

---

## 14. Delegates, Events & Handles

| Concept | C# | VB.NET | Notes |
|---|---|---|---|
| Declare delegate | `delegate void Notify(string msg);` | `Delegate Sub Notify(msg As String)` | Also `Delegate Function ... As ...` |
| Declare event | `public event EventHandler Clicked;` | `Public Event Clicked As EventHandler` | Same underlying CLR event |
| Raise event | `Clicked?.Invoke(this, EventArgs.Empty);` | `RaiseEvent Clicked(Me, EventArgs.Empty)` | Automatically thread-safe null check |
| Subscribe in code | `btn.Click += Btn_Click;` | `AddHandler btn.Click, AddressOf Btn_Click` | Must use `AddressOf` |
| Unsubscribe in code | `btn.Click -= Btn_Click;` | `RemoveHandler btn.Click, AddressOf Btn_Click` | Same |
| Declarative subscription (WebForms/WinForms) | Done in `.aspx` or `+=` | `WithEvents btn As Button` + `Sub btn_Click(...) Handles btn.Click` | Signature-level wiring via `Handles` |
| Custom event accessors | `event EventHandler E { add { } remove { } }` | `Custom Event E As EventHandler ... AddHandler(value) ... RemoveHandler(value) ... RaiseEvent(...) ... End Event` | Full control over backing delegates |

---

## 15. Async / Await & Iterators (Yield)

| Concept | C# | VB.NET |
|---|---|---|
| Async method (no return value) | `async Task SaveAsync()` | `Async Function SaveAsync() As Task` |
| Async method (void event handler) | `async void Btn_Click(...)` | `Async Sub Btn_Click(...)` |
| Async method (with return value) | `async Task<int> CountAsync()` | `Async Function CountAsync() As Task(Of Integer)` |
| Await expression | `var res = await DoAsync();` | `Dim res = Await DoAsync()` |
| Iterator method | `IEnumerable<int> GetNums() { yield return 1; yield break; }` | `Iterator Function GetNums() As IEnumerable(Of Integer) ... Yield 1 ... Return ... End Function` |

---

## 16. LINQ (Method & Query Syntax)

| Concept | C# | VB.NET |
|---|---|---|
| Method syntax | `items.Where(x => x.Id > 1).Select(x => x.Name)` | `items.Where(Function(x) x.Id > 1).Select(Function(x) x.Name)` |
| Query: `from` / `where` / `select` | `from x in items where x.Id > 1 select x.Name` | `From x In items Where x.Id > 1 Select x.Name` |
| Query: `orderby` | `orderby x.Price descending, x.Name` | `Order By x.Price Descending, x.Name Ascending` |
| Query: `let` | `let total = x.Qty * x.Price` | `Let total = x.Qty * x.Price` |
| Query: `join` | `join c in cats on p.CatId equals c.Id` | `Join c In cats On p.CatId Equals c.Id` |
| Query: `group by` | `group p by p.CatId into g` | `Group p By p.CatId Into g = Group` |
| Query: `Distinct` / `Take` / `Skip` | `.Distinct()` / `.Take(5)` / `.Skip(2)` | Works directly in VB query syntax too (`Distinct`, `Take 5`, `Skip 2`)! |
| Query: `Aggregate` | `.Sum(...)` / `.Count()` | Built into VB query syntax: `Aggregate p In items Into Sum(p.Price)` |

---

## 17. Attributes, Reflection & P/Invoke

| Concept | C# | VB.NET |
|---|---|---|
| Attribute on class/method | `[Serializable]` / `[Obsolete("Old")]` | `<Serializable()>` / `<Obsolete("Old")>` |
| Assembly-level attribute | `[assembly: AssemblyTitle("App")]` | `<Assembly: AssemblyTitle("App")>` |
| Multiple attributes | `[A, B]` | `<A(), B()>` |
| P/Invoke (Native DLL call) | `[DllImport("user32.dll")] static extern int ...` | `<DllImport("user32.dll")> Shared Function ...` **or** `Declare Function ... Lib "user32.dll" (...) As Integer` |

---

## 18. Preprocessor Directives

| Concept | C# | VB.NET |
|---|---|---|
| Conditional compile | `#if DEBUG ... #elif ... #else ... #endif` | `#If DEBUG Then ... #ElseIf ... #Else ... #End If` |
| Define constant | `#define MY_FLAG` | `#Const MY_FLAG = True` |
| Code region | `#region Helpers ... #endregion` | `#Region "Helpers" ... #End Region` |
| Suppress warning | `#pragma warning disable` | `#Disable Warning BC42021` / `#Enable Warning BC42021` |

---

## 19. VB.NET-Only Features vs C#-Only Features

### Unique to VB.NET (No Direct C# Syntax)
- **`Module` & `Static` local variables**
- **`With ... End With` blocks**
- **`Handles` & `WithEvents`** declarative event binding
- **`Select Case` ranges & comparisons** (`Case 1 To 10`, `Case Is >= 90`)
- **`ReDim Preserve`** for resizing arrays
- **`Like` wildcard operator**
- **XML Literals & XML Axis Properties** (`Dim xml = <Order Id=<%= id %>><Item>Book</Item></Order>`, `xml.<Item>.Value`, `xml.@Id`)
- **`My` namespace** (`My.Computer`, `My.Application`, `My.User`, `My.Settings`) in classic desktop/project templates
- **Built-in `Aggregate` / `Take` / `Skip` / `Distinct` keywords in LINQ Query Syntax**

### C# Features Not Available in VB.NET
- `record` / `record struct` types and `with` non-destructive mutation
- `init`-only & `required` properties
- Modern pattern matching (`switch` expressions, relational/property/list patterns)
- Top-level statements & file-scoped namespaces (`namespace X;`)
- `unsafe` blocks, pointers (`int*`), `stackalloc`, `fixed`
- `checked` / `unchecked` overflow blocks
- `ref struct`, `Span<T>` `ref` fields, `in` read-only ref parameters
- Primary constructors on classes/structs (non-record)
- Raw string literals (`"""..."""`) & collection expressions (`[1, 2, 3]`)
- `yield` inside lambdas or `async` streams (`await foreach` — VB consumes `IAsyncEnumerable` via `.GetAsyncEnumerator()` manually)
