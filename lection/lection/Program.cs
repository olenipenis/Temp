Console.WriteLine("sql, orm");



/*Scaffold-DbContext "Data Source=mssql; Initial Catalog=ispp5502; Persist Security Info=True;User ID=ispp5502; Password=5502; TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -Context DbContextContext -ContextDir Contexts -OutputDir Models -Force*/


using var context = new ShopContext();

var minPrice = 1000;
var products = context.Products.FromSql($"""
    select *
    from product
    where price < {minPrice}
    """);

Console.WriteLine(products.ToQueryString());


var title = "%a%";
var sortBy = "price";
products = context.Products.FromSqlRaw($"""
    select *
    from product
    where name like '%{title}%'
    order by {sortBy}
    """);
Console.WriteLine(products.ToQueryString());

var result = products.ToList();


var names = context.Database.SqlQuery<string>($"""select name from product""");

names = context.Database.SqlQuery<ProductDto>(
    $"select name from product");
var productDtos = context.Database.SqlQuery<string>(
    $"select name, price from product"
    );