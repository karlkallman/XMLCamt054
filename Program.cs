using System;
using System.Linq;
using System.Xml.Linq;

public class Program
{
    static void Main()
    {
        XNamespace ns = "urn:iso:std:iso:20022:tech:xsd:camt.054.001.04";
        XDocument doc = XDocument.Load("camt054.xml");
        var notifications = doc
            .Descendants(ns + "Ntfctn")
            .Select(n => new
            {
                Account = n.Element(ns + "Acct")?
                             .Element(ns + "Id")?
                             .Element(ns + "IBAN")?.Value,
                Transactions = n.Elements(ns + "Ntry")
                                .Select(entry => new
                                {
                                    Amount = entry.Element(ns + "Amt")?.Value,
                                    Currency = entry.Element(ns + "Amt")?.Attribute("Ccy")?.Value,
                                    CreditOrDebit = entry.Element(ns + "CdtDbtInd")?.Value,
                                    Date = entry.Element(ns + "BookgDt")?.Element(ns + "Dt")?.Value,
                                    Message = entry.Descendants(ns + "Ustrd").FirstOrDefault()?.Value
                                }).ToList()
            });

        foreach (var n in notifications)
        {
            Console.WriteLine($"Konto: {n.Account}");
            Console.WriteLine("Transaktioner:");
            foreach (var t in n.Transactions)
            {
                Console.WriteLine($"  Datum: {t.Date}");
                Console.WriteLine($"  Typ: {t.CreditOrDebit}");
                Console.WriteLine($"  Belopp: {t.Amount} {t.Currency}");
                Console.WriteLine($"  Meddelande: {t.Message}");
                Console.WriteLine();
            }
        }
    }
}