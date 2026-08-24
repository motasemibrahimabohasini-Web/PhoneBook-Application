using System.Collections.Generic;
using System;

public class PhoneBook
{

    private Dictionary<string, string> DicPhoneBook = new Dictionary<string, string>();
    public void Add(string Name, string PhoneNumber)
    {
        DicPhoneBook.Add(Name, PhoneNumber);
    }
    public string GetNumberByName(string Name)
    {
        return DicPhoneBook[Name];
    }
}
public class Program
{

    public static void Main(string[] args)
    {
        PhoneBook phoneBook = new PhoneBook();
        phoneBook.Add("Shadi", "0775548725");
        phoneBook.Add("Motasem", "898366");

        Console.WriteLine("Shadi Phone : "+phoneBook.GetNumberByName("Shadi") );

    }
}
