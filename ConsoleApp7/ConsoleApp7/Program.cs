int x = 10;
int y = 5;
int result = -1 ;
for (int i = x; i>0; i--)
{
    if (i % y== 0)
    {
        result = i;
        break;
    }
}
Console.WriteLine(result);