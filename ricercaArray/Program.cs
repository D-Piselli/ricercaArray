using System.ComponentModel.Design;

int r,c,x,i=0;
Console.WriteLine("inserisci la grandezza dell'array");
c=int.Parse(Console.ReadLine());
int[] array=new int[c];
Console.WriteLine("inserisci il valore di x per effettuare le ricerche( da 0 a 10 )");
x=int.Parse(Console.ReadLine());
Console.WriteLine("inserire il tipo di ricerca che si vuole fare (1;2;3;4)");
r=int.Parse(Console.ReadLine());
if (r == 1)
{
    bool cont=false;
   while(i<array.Length&&cont==false)
    {
        array[i] = Random.Shared.Next(11);
        if(array[i] == x)
        {
            cont = true;
        }
        i++;
    }
   if(cont == false)
    {
        Console.WriteLine("il valore di x non e' contenuto nell'array");
    }
    else
    {
        Console.WriteLine("il valore di x e' contenuto nell'array");
    }
}
else if (r == 2)
{
    int count=0;
    for (i = 0; i < array.Length; i++)
    {
        array[i] = Random.Shared.Next(11);
        if (array[i] == x)
        {
            count++;
        }
    }
    Console.WriteLine("il numero di volte che x e' contenuta e' " + count);
}
else if (r == 3)
{
    bool cont = false;
    while (i<array.Length&&cont==false)
    {
        array[i] = Random.Shared.Next(11);
        if(array[i] == x)
        {
            cont = true;
        }
    }
    if (cont == true)
    {
        Console.WriteLine("La x e' contenuta e la prima occorrenza si trova sulla " + (i - 1) + "a cella dell'array");
    }
    else
    {
        Console.WriteLine("la x non e' contenuta");
    }
}
else if (r == 4)
{

}
else
{
    Console.WriteLine("l'utente non ha inserito una ricerca fra le 4");
}