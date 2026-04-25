//Once you've got your C# extensions and the dotnet SDK you can run this with the play button or in the terminal type the following:
//cd DotNetSandbox
//dotnet run Program.cs
public class Tower 
{
    private int [] pole;
    private int pointer;

    public Tower(){
        pointer = 0;
        pole = new int[10];
    }
    public void push(int newData) //in C# void means it doesn't return anything (i.e. is a procedure)
    {
        //TODO Complete this procedure
        //If pole is empty or it's a valid move

            //add new data

            //amend pointer as necessary
    }

    public void printPole()
    {
        //Terrible print that doesn't look like a Hanoi pole TODO make this nice
        foreach(var item in yourArray)
        {
            Console.WriteLine(item.ToString());
        }
    }
    public static void Main(string [] args)
    {
        Console.WriteLine("Hello worlds!");
    }
}
