# Managed pointers — .NET sample

Runnable companion code for the post **"Managed pointers: .NET's third kind of reference"**.

- 🇬🇧 English — https://www.marilioalmeida.com/blog/managed-pointers/
- 🇧🇷 Português — https://www.marilioalmeida.com/pt/blog/ponteiros-gerenciados/

## What it shows

1. A `ref` return and a `ref` local — writing through a managed pointer into an array.
2. `Span<T>` as a window into memory: writing through a slice changes the original array.
3. Slicing allocates nothing (`GC.GetAllocatedBytesForCurrentThread` returns 0).
4. `in` — passing a large struct by readonly reference, no copy.

## Run

```bash
dotnet run -c Release
```

Requires the [.NET SDK](https://dotnet.microsoft.com/download) (9.0 or later).
