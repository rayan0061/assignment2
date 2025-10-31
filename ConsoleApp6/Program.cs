
//ass1
Console.WriteLine("enter the size of array");
int size=Convert.ToInt32(Console.ReadLine());

int[] array = new int[size];
double sum = 0;
for (int i = 0; i < size; i++)
{
    Console.WriteLine($"enter the element{i+1}");
    array[i] = Convert.ToInt32(Console.ReadLine());
    sum += array[i];
}
double average = sum / size;
for(int i=0;i<size;i++)
{ 
    if (array[i] > average)
        Console.WriteLine($" the element is greater the the avearge {average}==>{array[i]}"); 
} 
//ass2
Console.WriteLine("enter the size of array");
int size2 = Convert.ToInt32(Console.ReadLine());

int[] array2 = new int[size2];
for (int i = 0; i < size2; i++)
{
    Console.WriteLine($"enter the element{i + 1}");
    array2[i] = Convert.ToInt32(Console.ReadLine());
  
}
for (int i = size2 - 1; i >= 0; i--)
{ Console.WriteLine(array2[i]); }



//ass3
Console.WriteLine("enter any string");
String str=Console.ReadLine();
Dictionary<char,int> d = new Dictionary<char,int>();
char ch2='!';
foreach (char ch in str)
{
    if (d.ContainsKey(ch))
        d[ch]++;
    else
        d[ch] = 1;

}
foreach (char ch in str)
{
    if (d[ch] == 1)
    {
        ch2 = ch;
        break;
    }
}
    Console.WriteLine($"the first char that replyed once is {ch2}");      
            
            