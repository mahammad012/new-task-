int a =40;
int b =50;
int c =20;
int sum =a + b + c;
int minprice = a;
if (b < minprice)
{
    minprice = b;
}

if (c < minprice)
{
    minprice = c;
}
int totalsum = sum - minprice;
Console.WriteLine(totalsum);