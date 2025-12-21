using System.Reflection;
using System.Reflection.Metadata;

namespace DemoAccesor_001
{
    internal class Program
    {

        static void Main(string[] args)
        {
            string assemblyPath = @"C:\Users\Rohit\Desktop\C Prac dac\.NET\ASP.NET\Revice.Net\MyMath\EmployeeData\bin\Debug\net9.0\EmployeeData.dll";

            Assembly asm = Assembly.LoadFrom(assemblyPath);
            Type[] alltypes = asm.GetTypes();
            for (int i = 0; i < alltypes.Length; i++)
            {
                Type type = alltypes[i];
                object? dynamicallyCreateObject = asm.CreateInstance(type.FullName);
                MethodInfo[] allmethods = type.GetMethods();
                for (int j = 0; j < allmethods.Length; j++)
                {
                    string methodSignature = "";
                    MethodInfo currentMethod = allmethods[j];

                    methodSignature = methodSignature + $"{currentMethod.ReturnType.ToString()} {currentMethod.Name}(";

                    ParameterInfo[] allparameters = currentMethod.GetParameters();

                    for (int k = 0; k < allparameters.Length; k++)
                    {
                        ParameterInfo currentParameter = allparameters[k];

                        methodSignature = methodSignature + " " + currentParameter.ParameterType.ToString() + " " + currentParameter.Name + ",";
                        Console.WriteLine(methodSignature);

                        object[] userInputs = new object[allparameters.Length];

                        for (int p = 0; p < allparameters.Length; p++)
                        {
                            ParameterInfo para = allparameters[p];
                            Console.WriteLine($"Enter value for {para.Name} of" +
                                $"type {para.ParameterType.ToString}");
                            object? value = Convert.ChangeType(
                                Console.ReadLine(), para.ParameterType );

                            userInputs[p] = value;
                        }
                        methodSignature = methodSignature.Trim(',') + ")";
                        Console.WriteLine(methodSignature);
                    }
                    object? result = type.InvokeMember(
                               currentMethod.Name,
                               BindingFlags.Public |
                               BindingFlags.Instance |
                               BindingFlags.InvokeMethod, 
                               null,
                               dynamicallyCreateObject,
                               new object[] {10, 20});
                    Console.WriteLine($"Result = {result}"); 
                }
            }
        }
    }
}

