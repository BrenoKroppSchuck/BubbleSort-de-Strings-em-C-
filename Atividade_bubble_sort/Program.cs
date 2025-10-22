using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var dados = new[] { "uva", "Árvore", "maçã", "banana", "cão", "ação" };

        // Comparador sem cultura (binário)
        IComparer<string> cmp = StringComparer.Ordinal;
        // Para ignorar maiúsculas/minúsculas, troque por:
        // IComparer<string> cmp = StringComparer.OrdinalIgnoreCase;

        var a = (string[])dados.Clone();
        BubbleSort(a, cmp, descending: false);
        Console.WriteLine("Crescente  : " + string.Join(", ", a));

        var b = (string[])dados.Clone();
        BubbleSort(b, cmp, descending: true);
        Console.WriteLine("Decrescente: " + string.Join(", ", b));
    }

    static void BubbleSort(string[] arr, IComparer<string> comparer, bool descending = false)
    {
        if (arr == null || arr.Length < 2) return;

        int n = arr.Length;
        bool trocou;
        int fator = descending ? -1 : 1;

        do
        {
            trocou = false;
            for (int i = 1; i < n; i++)
            {
                // Se decrescente, invertemos o sinal da comparação
                if (fator * comparer.Compare(arr[i - 1], arr[i]) > 0)
                {
                    string tmp = arr[i - 1];
                    arr[i - 1] = arr[i];
                    arr[i] = tmp;
                    trocou = true;
                }
            }
            n--;
        } while (trocou);
    }
}
