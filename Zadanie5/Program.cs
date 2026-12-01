int[] artefakty = { 104, 208, 315, 421, 512, 630, 745, 890, 950 };

Console.Write("Dostępne artefakty: ");
for (int i = 0; i < artefakty.Length; i++)
{
    Console.Write($"{artefakty[i]}");
    if (i < artefakty.Length - 1)
    {
        Console.Write(", ");
    }
    if (i == artefakty.Length - 1)
    {
        Console.Write(".");
    }
}
Console.WriteLine();

int artifactId;
while (true)
{
    Console.WriteLine("Podaj identyfikator artefaktu: ");
    bool correctId = int.TryParse(Console.ReadLine(), out artifactId);
    if (!correctId)
    {
        Console.WriteLine("Identyfikator musi być liczbą!");
        continue;
    }
    if (artifactId < 1)
    {
        Console.WriteLine("Identyfikator nie może być liczbą ujemną lub mniejszą niż 0");
        continue;
    }
    break;
}

int left = 0;
int right = artefakty.Length - 1;
int foundId = -1;
while (left <= right)
{
    int middle = (left + right) / 2;
    if (artefakty[middle] == artifactId)
    {
        foundId = middle;
        break;
    }
    if (artefakty[middle] < artifactId)
    {
        left = middle + 1;
    }
    else
    {
        right = middle - 1;
    }
}

if (foundId != -1)
{
    Console.WriteLine($"Znaleziono artefakt {artifactId} na indeksie {foundId}");
}
else
{
    Console.WriteLine($"Nie znaleziono artefaktu {artifactId} na liście.");
}