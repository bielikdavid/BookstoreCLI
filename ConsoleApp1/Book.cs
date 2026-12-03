    internal class Book
    {
        public int Id { get; set; }
        public string Genre { get; set; }
        public string Publisher { get; set; }
        public string Author { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public int Price { get; set; }
        public int StockQty { get; set; }
        public float Rating { get; set; }

    public override string ToString() =>

        $"\t[{Id}] {Author}: {Title} ({Genre}, {Publisher}, {Year})\n" +
        $"\tÁr: {Price:C0}, készleten: {StockQty}db, értékelés:{Rating:0.0}/5,0 \n";
    }

