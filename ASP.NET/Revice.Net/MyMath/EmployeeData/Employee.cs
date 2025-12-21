using MyCustomAttributes;


namespace EmployeeData
{
    [Serializable]   // hibernating called as destinct   ( conc=verting the from and persisting it )
    [Table(TableName="Employee")]
    public class Employee
    {
        [TableColumn(ColumnName = "EId", ColumnType = "int")]
        public int Id { get; set; }

        [TableColumn(ColumnName = "Name", ColumnType = "varchar(50)")]
        public string EName { get; set; }

        [TableColumn(ColumnName = "Address", ColumnType = "varchar(50)")]
        public string EAddress { get; set; }
    }
}



// right click on employee > Add > Project reference > select MyCustomAttributes PRoject > Ok
// Check the emp project dependencies.