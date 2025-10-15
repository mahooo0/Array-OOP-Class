// Весь код верхнего уровня должен быть перед объявлениями классов
Student student =new Student( "John",20);
   Console.WriteLine($"{student.name} {student.age}");

#region Task 2
 Book book=new Book(3,3);
 book.PrintDubleMassive();
#endregion

#region Task 3
 int[,] DubleMassive={{1,2,3},{4,5,6},{7,8,9}};

 Matrix matrix=new Matrix(DubleMassive);
 matrix.SumOfDubleMassive();
#endregion

// Объявления классов идут после всего кода верхнего уровня
public class Student{
    public string name;
    public byte age;
   
    public Student( string name,byte age){
        this.name=name;
        this.age=age;
    }
}

 public class Book{
    public int[,] DubleMassive;
    public Book( int a,int b){
        this.DubleMassive= new int[a,b];
    }
    public void PrintDubleMassive(){
        for(int i=0;i<DubleMassive.GetLength(0);i++){
            for(int j=0;j<DubleMassive.GetLength(1);j++){
                Console.Write(DubleMassive[i,j]+" ");
            }
            Console.WriteLine();
        }
    }

 }
 public class Matrix{
    public int[,] DubleMassive;
    
     public Matrix(int[,] DubleMassive){
        this.DubleMassive=DubleMassive;
    }
    public void SumOfDubleMassive(){
        int sum=0;
        for(int i=0;i<DubleMassive.GetLength(0);i++){
            for(int j=0;j<DubleMassive.GetLength(1);j++){
                sum+=DubleMassive[i,j];
            }
        }
        Console.WriteLine(sum);

    }
   
 }