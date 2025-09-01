using System;

Console.WriteLine("Enter your full Name");
string FullName = Console.ReadLine();

Console.WriteLine("Enter your age");
int age = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter your score");
double score = Convert.ToDouble(Console.ReadLine());

string result =$"Hello {FullName}, you are {age} yers old. You scored {score}";
Console.WriteLine(result);

if(score<100 && score>70)
{
    Console.WriteLine("Your grade is A");
}

else if(score<70 && score>50)
{
    Console.WriteLine("Your grade is B");
}

else if(score<50 && score>35)
{
    Console.WriteLine("Your grade is C");
}

else if(score<35 && score>0)
{
    Console.WriteLine("Your grade is F");
}

else
{
    Console.WriteLine("Wrong score please input the right score");
}