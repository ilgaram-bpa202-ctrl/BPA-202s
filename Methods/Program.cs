//Verilən ədədin cüt olub olmadığını yoxlayan method yazın. Return type: bool.
#region Task1
//bool yoxla = Eded(int.Parse(Console.ReadLine()));

//static bool Eded(int integer)
//{
//    if (integer %2== 0)
//    {
//        Console.WriteLine("eded cutdur");
//        return true;
//    }
//    else
//    {
//        Console.WriteLine("eded tekdir");
//        return false;
//    }
//}
#endregion

//Fahrenheit ilə verilmiş dəyəri Celsius-a çevirən method yazın. Kəsr ədəd daxil etmək olsun.
#region Task2
//float cevir = FtoC(float.Parse(Console.ReadLine()));
//Console.WriteLine(cevir);

//static float FtoC(float f)
//{
//    float fahrenheit = f;
//    float c = ((f - 32) * 5 / 9);
//    return c;
//}
#endregion

//Verilmiş ədədin bütün bölənlərini array-a yığıb return edən method yazın.
#region Task3
//int p = 0;
//int[] arr = new int[360];
//int n = 360;
//for (int i = 1; i <= n; i++)
//{
//	if (n % i == 0)
//	{
//		p++;
//		//Console.WriteLine(i);
//		for (int j = 0; j < p - 1; j++)
//		{
//			arr[p] = i;
//			Console.WriteLine(arr[i]);
//		}
//	}
//}

#endregion

//Verilmiş ədədin faktorialını hesablayan method yazın.
#region Task4

//int eded =int.Parse(Console.ReadLine());
//int hasil = Factorial(eded);
//Console.WriteLine(hasil);
//static int Factorial(int eded)
//{
//    int hasil = 1;
//    for (int i = 1; i <= eded; i++)
//	{

//        hasil *= i;
//        //Console.WriteLine(hasil);
//		return hasil;
//	}
//}


#endregion

//Verilmiş ədədin sadə ədəd olub olmadığını yoxlayan method yazın. Return type: bool.
#region Task5
//int eded = int.Parse(Console.ReadLine());
//bool cavab = SadeEded(eded);
//Console.WriteLine(cavab);
//static bool SadeEded(int eded)
//{
//    int say = 0;
//    for (int i = 1; i <= eded; i++)
//    {
//        if (eded % i == 0)
//        {
//            say++;
//        }
//        if (say > 2)
//        {
//            return false;
//        }
//    }
//    return true;

//}
#endregion

//Verilmiş massivdəki ədədlərin ədədi ortasını ekrana çap edən method yazın.
#region Task6
int[] ededler = { 5, 10, 15, 20 };
float orta = FindOrta(ededler);
Console.WriteLine("Orta: " + orta);
static float FindOrta(int[] par) 
{
    float cem = 0;
    float orta = 0;
    
    foreach (int item in par)
    {
        cem += item;
    }  
    orta = cem / (par.Length);
    Console.WriteLine(orta);
    return orta;

}
#endregion