//singleton
class ConfigurationManager
{
    private static ConfigurationManager instance;
    private static readonly object lockObj = new object();
    private Dictionary<string, string> settings;
    public void Load()
    {
        settings["name"] = "multiapp";
        settings["version"] = "1.0";
        settings["lang"] = "ru";
    }
    public string Get(string k)
    {
        if (settings.ContainsKey(k))
        {
            return settings[k];
        }
        else
        {
            return "no key";
        }
    }
    public void Set(string k, string v)
    {
        settings[k] = v;
    }
    private ConfigurationManager()
    {
        settings = new Dictionary<string, string>();
        Load();
    }
    public static ConfigurationManager GetInstance()
    {
        if (instance == null)
        {
            lock (lockObj)
            {
                if (instance == null)
                {
                    instance = new ConfigurationManager();
                }
            }
        }
        return instance;
    }
}

//builder
interface IReportBuilder
{
    void SetHeader(string header);
    void SetContent(string content);
    void SetFooter(string footer);
    Report GetReport();
}
class TextReportBuilder : IReportBuilder
{
    private Report report = new Report();
    public void SetHeader(string header)
    {
        report.header = header;
    }
    public void SetContent(string content)
    {
        report.content = content;
    }
    public void SetFooter(string footer)
    {
        report.footer = footer;
    }
    public Report GetReport()
    {
        return report;
    }
}

class HtmlReportBuilder : IReportBuilder
{
    private Report report = new Report();
    public void SetHeader(string header)
    {
        report.header = "<h1>" + header + "</h1>";
    }
    public void SetContent(string content)
    {
        report.content = "<p>" + content + "</p>";
    }
    public void SetFooter(string footer)
    {
        report.footer = "<footer>" + footer + "</footer>";
    }
    public Report GetReport()
    {
        return report;
    }
}
class ReportDirector
{
    public void ConstructReport(IReportBuilder builder)
    {
        builder.SetHeader("Report Header");
        builder.SetContent("Report Content");
        builder.SetFooter("Report Footer");
    }
}
class Report
{
    public string header;
    public string content;
    public string footer;
    public void Show()
    {
        Console.WriteLine(header);
        Console.WriteLine(content);
        Console.WriteLine(footer);
    }
}

//prototype
class Order : ICloneable
{
    public List<Product> Products = new List<Product>();
    public List<Discount> Discounts = new List<Discount>();
    public double DeliveryCost;
    public string PaymentMethod;
    public object Clone()
    {
        Order copy = new Order();
        copy.DeliveryCost = DeliveryCost;
        copy.PaymentMethod = PaymentMethod;

        foreach (var p in Products)
            copy.Products.Add((Product)p.Clone());

        foreach (var d in Discounts)
            copy.Discounts.Add((Discount)d.Clone());
        return copy;
    }
    public void Print()
    {
        Console.WriteLine("zakaz:");
        foreach (var p in Products)
            Console.WriteLine($"tovar: {p.name}, cena: {p.price}, skolko: {p.quantity}");
        foreach (var d in Discounts)
            Console.WriteLine($"skidka: {d.name}, summa: {d.amount}");
        Console.WriteLine($"dostavka: {DeliveryCost}, oplata: {PaymentMethod}");
    }
}
class Product : ICloneable
{
    public string name;
    public double price;
    public int quantity;
    public Product(string name, double price, int quantity)
    {
        this.name = name;
        this.price = price;
        this.quantity = quantity;
    }
    public object Clone()
    {
        return new Product(name, price, quantity);
    }
}
class Discount : ICloneable
{
    public string name;
    public double amount;

    public Discount(string name, double amount)
    {
        this.name = name;
        this.amount = amount;
    }
    public object Clone()
    {
        return new Discount(this.name, this.amount);
    }
}
class Program
{
    static void Main()
    {
        //singleton
        var c1 = ConfigurationManager.GetInstance();
        var c2 = ConfigurationManager.GetInstance();
        Console.WriteLine(c1.Get("name"));
        Console.WriteLine(c2.Get("lang"));
        if (c1 == c2)
        {
            Console.WriteLine("c1 == c2");
        }
        Console.WriteLine();
        
        //builder
        ReportDirector director = new ReportDirector();
        
        TextReportBuilder textBuilder = new TextReportBuilder();
        director.ConstructReport(textBuilder);
        Report textReport = textBuilder.GetReport();
        Console.WriteLine("text report:");
        textReport.Show();
        Console.WriteLine();

        HtmlReportBuilder htmlBuilder = new HtmlReportBuilder();
        director.ConstructReport(htmlBuilder);
        Report htmlReport = htmlBuilder.GetReport();
        Console.WriteLine("HTML report");
        htmlReport.Show();
        Console.WriteLine();

        //prototype
        Order prototype = new Order();
        prototype.Products.Add(new Product("telefon", 100000, 1));
        prototype.Products.Add(new Product("chexol", 5000, 2));
        prototype.Discounts.Add(new Discount("noviy god", 50));
        prototype.DeliveryCost = 15;
        prototype.PaymentMethod = "karta";

        Order order1 = (Order)prototype.Clone();
        order1.Products[0].quantity = 2;
        order1.PaymentMethod = "nalichka";
        Order order2 = (Order)prototype.Clone();
        order2.Products.Add(new Product("naushniki", 25000, 1));
        prototype.Print();
        Console.WriteLine();
        order1.Print();
        Console.WriteLine();
        order2.Print();
    }
}