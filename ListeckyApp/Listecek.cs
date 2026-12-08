namespace ListeckyApp
{
    public class Listecek
    {
        public int Id { get; set; }
        public string Text { get; set; } = "";
        public string Barva { get; set; } = "#FFF59D";
        public bool Splneno { get; set; }
        public double X { get; set; } = 30;
        public double Y { get; set; } = 30;
        public bool NaPlose { get; set; }
        public bool SkrytyNaPlose { get; set; }
    }
}