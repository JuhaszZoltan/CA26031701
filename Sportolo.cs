class Sportolo
{
    public int Helyezes { get; set; }
    public float Eredmeny { get; set; }
    public string Nev { get; set; }
    public string OrszagKod { get; set; }
    public string Helyszin { get; set; }
    public DateOnly Datum { get; set; }

    public Sportolo(string  sor)
    {
        var tmp = sor.Split(';');
        Helyezes = int.Parse(tmp[0]);
        Eredmeny = float.Parse(tmp[1]);
        Nev = tmp[2];
        OrszagKod = tmp[3];
        Helyszin = tmp[4];
        Datum = DateOnly.Parse(tmp[5]);
    }
}
