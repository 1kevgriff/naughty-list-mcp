---
theme: default
title: The Naughty List MCP
info: "C# 15 unions + MCP: an exhaustive switch keeps a human in the loop."
class: text-center
transition: slide-left
aspectRatio: 16/9
canvasWidth: 1280
mdc: true
---

<div class="text-8xl font-black tracking-widest text-red-600 border-8 border-red-600 inline-block px-10 py-4 -rotate-6">
TOP SECRET
</div>

---
layout: center
class: text-center
---

# Santa's workshop runs on .NET

---
layout: center
class: text-center
---

# C# Advent 2026

<img src="/csadvent-qr.svg" alt="QR code for csadvent.christmas" class="mx-auto my-6 w-64 h-64 rounded" />

[csadvent.christmas](https://csadvent.christmas/)

---
layout: center
class: text-center
---

# Santa's workshop is cutting edge

---
layout: center
class: text-center
---

# .NET 11 and MCPs

---
layout: center
class: text-center
---

# How the elves ask

<div class="flex items-center justify-center gap-4 mt-10 text-2xl">
  <div class="border-4 border-green-600 rounded-xl px-6 py-4">🧝 Elf</div>
  <div class="text-4xl">→</div>
  <div class="border-4 border-orange-500 rounded-xl px-6 py-4">🤖 Claude</div>
  <div class="flex flex-col items-center"><div class="text-base font-mono opacity-70">stdio</div><div class="text-4xl">→</div></div>
  <div class="border-4 border-purple-600 rounded-xl px-6 py-4">NaughtyListMcp<div class="text-base opacity-70">.NET 11</div></div>
  <div class="text-4xl">→</div>
  <div class="border-4 border-red-600 rounded-xl px-6 py-4">📜 SantasList</div>
</div>

<div class="mt-10 text-xl opacity-80">Two tools: <code>check_naughty_list</code> and <code>pull_list</code></div>

<!--
The AI never sees the code or the list file. It only calls the two MCP tools over stdio.
-->

---
layout: center
---

# Open vs closed

<div class="grid grid-cols-2 gap-10 mt-8 text-2xl">
  <div class="border-4 border-gray-400 rounded-xl p-6">
    <div class="font-bold mb-4 font-mono">abstract record · interface · enum</div>
    <div>Anyone can add a case</div>
    <div class="text-3xl my-2">↓</div>
    <div>Compiler can't know every case</div>
    <div class="text-3xl my-2">↓</div>
    <div class="font-mono text-red-500">_ => throw</div>
  </div>
  <div class="border-4 border-green-600 rounded-xl p-6">
    <div class="font-bold mb-4 font-mono">union</div>
    <div>A closed list of types</div>
    <div class="text-3xl my-2">↓</div>
    <div>Compiler knows every case</div>
    <div class="text-3xl my-2">↓</div>
    <div class="font-mono text-green-600">no default arm</div>
  </div>
</div>

<div v-click class="mt-6 text-xl text-center opacity-80">Even enums: <code>(CheckResult)42</code> compiles 😬</div>

<!--
Setup line: "Anyone can inherit from CheckResult, so the compiler can't check my switch."
Click: even an enum is open. Any int casts to it, so an enum switch with no default gives CS8524.
-->

---

# Three ways to be open

````md magic-move
```csharp
public abstract record CheckResult;
public sealed record Nice(string Name) : CheckResult;
public sealed record Naughty(string Name) : CheckResult;

// anywhere, any assembly:
public record CoalOnly(string Name) : CheckResult; // 😬 compiles

result switch
{
    Nice => "🎁",
    Naughty => "🪨",
    _ => throw new UnreachableException(),
};
```
```csharp
public interface ICheckResult { }
public record Nice(string Name) : ICheckResult;
public record Naughty(string Name) : ICheckResult;

// anywhere, any assembly:
public record CoalOnly(string Name) : ICheckResult; // 😬 compiles

result switch
{
    Nice => "🎁",
    Naughty => "🪨",
    _ => throw new UnreachableException(),
};
```
```csharp
public enum CheckResult { Nice, Naughty }

// any int casts to an enum:
var result = (CheckResult)42; // 😬 compiles

result switch
{
    CheckResult.Nice => "🎁",
    CheckResult.Naughty => "🪨",
    _ => throw new UnreachableException(),
};
```
````

<!--
Step 1: abstract record. Sealing Nice and Naughty doesn't close CheckResult.
Step 2: interface. Same hole: any type can implement it.
Step 3: enum. Looks closed, but (CheckResult)42 compiles. Without the default arm you get CS8524.
All three need the "_ => throw" arm. That's the crash from the story.
-->

---
layout: center
class: text-center
---

# A union is a closed list

<div class="font-mono text-5xl mt-10">
CheckResult = <span class="text-green-600">Nice</span> | <span class="text-red-600">Naughty</span> | <span class="text-gray-500">CoalOnly</span>
</div>

<div v-click class="text-3xl mt-10 opacity-80">…and nothing else. Ever.</div>

<!--
Say it word for word: "A union is a closed list of types. Because the compiler knows every case, it checks the switch for me."
-->

---

# With C# 15 unions

<div class="text-xl mb-4">Santa adds a new result: <code>CoalOnly</code> 🪨</div>

````md magic-move
```csharp
public union CheckResult(Nice, Naughty);

result switch
{
    Nice n => $"🎁 {n.Name} is NICE!",
    Naughty n => $"🪨 {n.Name} is NAUGHTY.",
};
```
```csharp
public union CheckResult(Nice, Naughty, CoalOnly); // new!

result switch
{
    Nice n => $"🎁 {n.Name} is NICE!",
    Naughty n => $"🪨 {n.Name} is NAUGHTY.",
};
```
````

<div v-click class="mt-4 font-mono text-xl text-red-500">
$ dotnet build<br>
error CS8509: The switch expression does not handle all possible values of its input type (it is not exhaustive). For example, the pattern 'CoalOnly' is not covered. 🛑
</div>

<!--
Step 1: the union. No default arm. Step 2: add CoalOnly to the union. Step 3: the build fails with CS8509 (promoted to an error in the csproj). Fix: add a CoalOnly arm.
-->

---

# The fix

````md magic-move
```csharp
public union CheckResult(Nice, Naughty, CoalOnly);

result switch
{
    Nice n => $"🎁 {n.Name} is NICE!",
    Naughty n => $"🪨 {n.Name} is NAUGHTY.",
};
```
```csharp
public union CheckResult(Nice, Naughty, CoalOnly);

result switch
{
    Nice n => $"🎁 {n.Name} is NICE!",
    Naughty n => $"🪨 {n.Name} is NAUGHTY.",
    CoalOnly c => $"⚫ {c.Name} gets COAL ONLY.", // new!
};
```
````

<div v-click class="mt-4 font-mono text-2xl text-green-600">$ dotnet build → Build succeeded ✅</div>

<div v-click class="mt-2 text-2xl">The elf never sees the bug, because it never ships. 🎅</div>

<!--
Payoff. The compiler caught it; one new arm and the build is green.
-->

---
layout: full
class: "!p-0"
---

<div class="h-full w-full grid grid-cols-2 text-white">
  <div class="flex flex-col items-center justify-center bg-gray-800">
    <div class="text-5xl font-bold opacity-80">BEFORE</div>
    <div class="text-[12rem] leading-none my-4">💥</div>
    <div class="text-6xl font-black">RUNTIME</div>
  </div>
  <div class="flex flex-col items-center justify-center bg-green-700">
    <div class="text-5xl font-bold opacity-80">C# 15 UNIONS</div>
    <div class="text-[12rem] leading-none my-4">🛑</div>
    <div class="text-6xl font-black">COMPILE</div>
  </div>
  <div class="absolute bottom-10 left-1/2 -translate-x-1/2 bg-yellow-300 text-red-700 font-mono font-black text-5xl px-8 py-3 rounded-2xl rotate-[-3deg] shadow-2xl">CS8509 🎅</div>
</div>

<!--
Outro. "Unions turn runtime crashes into build errors. Try them in .NET 11."
-->

---
layout: full
class: "!p-0"
---

<div class="h-full w-full flex items-center justify-between px-20 bg-gradient-to-br from-red-700 to-red-900 text-white">
  <div>
    <div class="text-4xl font-bold opacity-90">Santa's Naughty List</div>
    <div class="text-[11rem] leading-none font-black tracking-tight">C# 15</div>
    <div class="text-[7rem] leading-none font-black text-yellow-300">UNIONS</div>
    <div class="mt-6 inline-block bg-white text-red-700 font-mono font-bold text-4xl px-6 py-2 rounded-xl -rotate-2">+ MCP</div>
  </div>
  <div class="relative w-[36rem] self-end">
    <img src="/kevin-headshot.png" alt="Kevin Griffin" class="w-full block" />
    <img src="/santa-hat.svg" alt="" class="absolute top-0 -mt-[19%] left-[35%] w-[45%] rotate-[6deg]" />
  </div>
</div>

<!--
YouTube thumbnail A. Export: pnpm exec slidev export --format png --range 13
-->

---
layout: full
class: "!p-0"
---

<div class="h-full w-full grid grid-cols-2 text-white">
  <div class="flex flex-col items-center justify-center bg-gray-800">
    <div class="text-5xl font-bold opacity-80">BEFORE</div>
    <div class="text-[12rem] leading-none my-4">💥</div>
    <div class="text-6xl font-black">RUNTIME</div>
  </div>
  <div class="flex flex-col items-center justify-center bg-green-700">
    <div class="text-5xl font-bold opacity-80">C# 15 UNIONS</div>
    <div class="text-[12rem] leading-none my-4">🛑</div>
    <div class="text-6xl font-black">COMPILE</div>
  </div>
  <div class="absolute bottom-10 left-1/2 -translate-x-1/2 bg-yellow-300 text-red-700 font-mono font-black text-5xl px-8 py-3 rounded-2xl rotate-[-3deg] shadow-2xl">CS8509 🎅</div>
</div>

<!--
YouTube thumbnail B. Export: pnpm exec slidev export --format png --range 14
-->
