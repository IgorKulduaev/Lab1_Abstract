Console.Write("Введите кол-во долларов:");
decimal dollars = decimal.Parse(Console.ReadLine()!);
Dollar Dollar = new Dollar(dollars);
Console.WriteLine(Dollar);

Console.Write("Введите кол-во Евро:");
decimal euros = decimal.Parse(Console.ReadLine()!);
Euro Euros = new Euro(euros);
Console.WriteLine(Euros);
abstract class Currency
{
    public abstract decimal amount();
}
class Dollar : Currency
{
    private decimal dollars;
    public Dollar(decimal dollars)
    {
        this.dollars = dollars;
    }

    public decimal Dollars
    {
        get { return dollars; }
        set { if (value > 0) dollars = value; }
    }


    public override decimal amount() => dollars * 90;


    public override string? ToString()
    {
        return $"{dollars} долларов = {amount()} рублей ";
    }
}
class Euro : Currency
{
    private decimal euros;
    public Euro(decimal euros)
    {
        this.euros = euros;
    }

    public decimal Euros
    {
        get { return euros; }
        set { if (value > 0) euros = value; }
    }


    public override decimal amount() => euros * 100;


    public override string? ToString()
    {
        return $"{euros} долларов = {amount()} рублей ";
    }
}