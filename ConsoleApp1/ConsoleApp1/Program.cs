int reqem = 21;
bool murekkeb = false;
for (int i = 2; i < reqem; i++)
{
    if (reqem % i == 0)
    {
        murekkeb = true;
        break;
    }
}
if (murekkeb)
        Console.WriteLine("murekkeb");
    else
        Console.WriteLine("sade");

        
    
