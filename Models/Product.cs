// =====================================================================
//  MODEL = the shape of your data.
//  One C# class  =  one TABLE in the database.
//  One property  =  one COLUMN in that table.
//  One object (new Product())  =  one ROW in that table.
// =====================================================================

namespace HRsystem.Models;

public class Product
{
    // "Id" is special: Entity Framework (EF) sees the name "Id" and makes it
    // the PRIMARY KEY (unique number for each row).
    // The database fills it automatically (1, 2, 3, ...) when you add a product.
    public int Id { get; set; }

    // The product name. "= string.Empty" gives it a default value ("")
    // so it is never null.
    public string Name { get; set; } = string.Empty;

    // The price. Always use "decimal" for money (not double or float),
    // because decimal does not make rounding mistakes.
    public decimal Price { get; set; }
}

// { get; set; } means:
//   get -> you can READ the value   :  var n = product.Name;
//   set -> you can WRITE the value  :  product.Name = "Phone";
