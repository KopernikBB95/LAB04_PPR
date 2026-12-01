int[,] mapa = {

    { 5,  0, 12,  3 },

    { 8, 15,  2,  0 },

    { 4,  7, 20,  6 }

};
int totalGold = 0;
int maxGold = 0;
int maxGoldRow = 0;
int maxGoldCol = 0;


for (int row = 0; row < mapa.GetLength(0); row++)
{
    for (int col = 0; col < mapa.GetLength(1); col++)
    {
        int currentValue = mapa[row, col];
        Console.Write($"{currentValue} ");
        totalGold += currentValue;

        if (currentValue > maxGold)
        {
            maxGold = currentValue;
            maxGoldRow = row;
            maxGoldCol = col;
        }
    }
    Console.WriteLine();
}
Console.WriteLine($"Ilość wierszy w mapie: {mapa.GetLength(0)}");
Console.WriteLine($"Ilość kolumn w mapie: {mapa.GetLength(1)} ");
Console.WriteLine($"Łączna ilość złota: {totalGold}");
Console.WriteLine($"Najwięcej złota w jednym indeksie: {maxGold}. Znalezione na indeksie [{maxGoldRow}, {maxGoldCol}]");