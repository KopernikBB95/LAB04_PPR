int [] artefakty = {104, 208, 315, 104, 421, 512, 208, 630};

/*Console.Write("Dostępne artefakty: ");
foreach (int artifactId in artefakty)
{
    Console.Write($" {artifactId}");
}
Console.WriteLine();
*/

Console.Write("Dostępne artefakty: ");
for (int i = 0; i < artefakty.Length; i++)
{
    Console.Write($"{artefakty[i]}");
    if (i < artefakty.Length -1)
    {
        Console.Write(", ");
    }
    if (i == artefakty.Length -1)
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
        Console.WriteLine("Identyfikator musi być liczbą");
        continue;
    }
        if (artifactId < 1)
    {
        Console.WriteLine("Identyfikator nie może być liczbą ujemną lub 0 :c");
        continue;
    }
    break;
}
Console.WriteLine($"Wybrany identyfikator: {artifactId}");
int firstOccurrence = -1;
int totalOccurrence = 0;

for (int i = 0; i < artefakty.Length; i++)
{
    if (artefakty[i] == artifactId && firstOccurrence == -1)
    {
        firstOccurrence = i;
    }
    if (artefakty[i] == artifactId)
    {
        totalOccurrence++;
    }
}

if (firstOccurrence == -1)
{
    Console.WriteLine("Nie znaleziono artefaktu");
}

else
{
    Console.WriteLine($"Artefakt {artifactId} znaleziony!");
    Console.WriteLine($"Pierwsze wystąpienie artefaktu na indeksie: {firstOccurrence}");
    Console.WriteLine($"Artefakt wystąpił na liście {totalOccurrence} razy");
}
