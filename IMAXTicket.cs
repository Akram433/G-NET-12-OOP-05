using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assigment_5;

public class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public IMAXTicket(string movie, decimal price, bool is3D)
        : base(movie, price)
    {
        Is3D = is3D;

        if (Is3D)
            Price += 30;
    }

    public override void Print()
    {
        Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        return new IMAXTicket(MovieName, Price, Is3D);
    }
}