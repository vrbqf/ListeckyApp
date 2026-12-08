namespace ListeckyApp;

public class Listecek
{
    public int Id { get; set; } // LiteDB si ho sama automaticky navyšuje (1, 2, 3...)
    public string Text { get; set; } = string.Empty;
    public string Barva { get; set; } = "#FFF59D"; // Výchozí žlutá barva lístečku
    public bool Splneno { get; set; } = false;
    public double X { get; set; } = 40; // Pozice na nástěnce
    public double Y { get; set; } = 40;
}