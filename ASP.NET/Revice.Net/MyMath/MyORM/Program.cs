using MyCustomAttributes;
using System.Reflection;
using System.Runtime.Serialization;

namespace MyORM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            object obj = new Program();
            Program myObj = obj as Program; 
            string assemblyPath =
                @"C:\Users\Rohit\Desktop\C Prac dac\.NET\ASP.NET\Revice.Net\MyMath\EmployeeData\bin\Debug\net9.0\EmployeeData.dll";
                Assembly assembly = Assembly.LoadFrom(assemblyPath);
            Type[] types = assembly.GetTypes();

            for (int i = 0; i < types.Length; i++)
            {
                Type t = types[i];
                Attribute[] allAttributes = t.GetCustomAttributes().ToArray();

              
                for (int j = 0; j < allAttributes.Length; j++)
                {
                    Attribute allAttri = allAttributes[j];
                    if (allAttri is SerializableAttribute)
                    {
                        Console.WriteLine($"Type : {t.FullName} is serializable");
                    }

                    string query = $" Create Table ";
                    if (allAttri is Table)
                    {
                        Table table = allAttri as Table;
                        query = query + table.TableName + " (";
                    }

                    PropertyInfo[] allProps = t.GetProperties();  


                    for(int k = 0;  k < allProps.Length; k++)
                    {
                        PropertyInfo prop = allProps[k];
                        Attribute[] propAttri = prop.GetCustomAttributes().ToArray();

                        for (int m = 0; m < propAttri.Length; m++)
                        {
                            Attribute attribute = propAttri[m];

                            if (attribute is TableColumn)
                            {
                                TableColumn column = (TableColumn)attribute;
                                query = query + column.ColumnName + " " + column.ColumnType + ",";
                            }
                        }  
                    }
                    query = query.TrimEnd(',') + ");";
                    // Console.WriteLine(query);

                    string filePath = @"C:\Users\Rohit\Desktop\C Prac dac\.NET\ASP.NET\Revice.Net\MyMath\MyORM\DB\MyQuery.sql";
                    File.WriteAllText(filePath, query);
                    Console.WriteLine("Done");
                }
                
            }
        }
    }
}
