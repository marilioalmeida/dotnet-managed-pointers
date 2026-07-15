// Companion code for the post "Managed pointers: the ref you use every day".
//   EN: https://www.marilioalmeida.com/blog/managed-pointers/
//   PT: https://www.marilioalmeida.com/pt/blog/ponteiros-gerenciados/
//
// Run with: dotnet run -c Release

static class Program
{
    // A ref return hands back a managed pointer INTO the array.
    static ref int Max(int[] a)
    {
        int idx = 0;
        for (int i = 1; i < a.Length; i++)
            if (a[i] > a[idx]) idx = i;
        return ref a[idx];
    }

    // 'in' = a readonly managed pointer: passed by reference, can't be written.
    static long Sum(in Big b) => b.A + b.B + b.C + b.D;

    static void Main()
    {
        Section("1. ref return + ref local: write through a reference into an array");
        int[] scores = { 10, 90, 30 };
        ref int top = ref Max(scores);   // top aliases scores[1]
        top = 0;                         // writes through the managed pointer
        Console.WriteLine($"scores = [{string.Join(", ", scores)}]");

        Section("2. Span<T>: a window into memory, no copy");
        int[] data = { 1, 2, 3, 4, 5 };
        Span<int> middle = data.AsSpan(1, 3);   // {2,3,4} - no copy
        middle[0] = 99;                          // writes through into data
        Console.WriteLine($"data = [{string.Join(", ", data)}]");

        Section("3. Slicing allocates nothing");
        long before = GC.GetAllocatedBytesForCurrentThread();
        Span<int> slice = data.AsSpan(1, 3);
        slice[1] += 1;
        long after = GC.GetAllocatedBytesForCurrentThread();
        Console.WriteLine($"bytes allocated by slicing: {after - before}");

        Section("4. in: pass a big struct by readonly reference (no copy)");
        var big = new Big { A = 1, B = 2, C = 3, D = 4 };
        Console.WriteLine($"Sum(in big): {Sum(in big)}");
    }

    struct Big { public long A, B, C, D; }

    static void Section(string t) => Console.WriteLine($"\n=== {t} ===");
}
